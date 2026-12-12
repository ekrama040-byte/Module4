using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using AddisEats.Api.Authorization;
using AddisEats.Api.Errors;
using AddisEats.Api.Filters;
using AddisEats.Api.Middleware;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Kestrel hardening: remove Server header and cap request body at 2 MB
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 2 * 1024 * 1024;
});

// 2. Fail fast if Jwt:Key is missing from user-secrets / environment
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key is missing or shorter than 32 characters. Configure it via dotnet user-secrets or environment variables.");
}
// In service registration:
builder.Services.AddSignalR();

// Update CORS policy so SignalR negotiate/WebSockets work from the frontend:
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// After app.MapControllers():
app.MapHub<OrderHub>("/hubs/orders");
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<IEmailSender, FileEmailSender>();
builder.Services.AddScoped<FileEmailSender>();
builder.Services.AddScoped<IEmailSender, RetryingEmailSender>();
builder.Services.AddScoped<IOrderEventHandler, OrderPlacedNotificationHandler>();
builder.Services.AddSingleton<IDomainEventBus, InMemoryDomainEventBus>();
builder.Services.AddSingleton<IDeadLetterStore, InMemoryDeadLetterStore>();
builder.Services.AddScoped<IEmailSender, FileEmailSender>();
builder.Services.AddScoped<INotificationChannel, EmailNotificationChannel>();
builder.Services.AddScoped<INotificationChannel, FileSmsNotificationChannel>();
builder.Services.AddHostedService<NotificationBackgroundWorker>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddSingleton<IBackgroundJobQueue>(_ => new BoundedBackgroundJobQueue(capacity: 100));
builder.Services.AddHostedService<NotificationWorker>();
builder.Services.AddSingleton<IBackgroundJobQueue>(_ => new BoundedBackgroundJobQueue(capacity: 100));
builder.Services.AddSingleton<IDeadLetterStore, InMemoryDeadLetterStore>();

builder.Services.AddHostedService<NotificationWorker>();
builder.Services.AddHostedService<OrphanedFileSweeperService>();
builder.Services.AddHostedService<DailyDigestService>();
builder.Services.AddScoped<IAiClient>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var aiEnabled = config.GetValue<bool>("Ai:Enabled", false);

    IAiClient inner = aiEnabled
        ? sp.GetRequiredService<OpenAiComplaintClient>()
        : new FakeAiClient(sp.GetRequiredService<ILogger<FakeAiClient>>());

    return new CachingAiClient(inner, sp.GetRequiredService<ILogger<CachingAiClient>>());
});
builder.Services.AddHttpClient<OpenAiComplaintClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Ai:BaseUrl"] ?? "https://api.openai.com/v1/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddControllers(options =>
    {
        options.Filters.Add<AuditActionFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage)
                        .ToArray());

            return ApiProblem.Create(
                context.HttpContext,
                StatusCodes.Status400BadRequest,
                "VALIDATION_FAILED",
                "One or more validation errors occurred",
                "See the errors property for details.",
                errors);
        };
    });

// 3. JWT Bearer authentication with unified 401/403 ProblemDetails
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                await WriteProblemAsync(
                    context.HttpContext,
                    StatusCodes.Status401Unauthorized,
                    "UNAUTHORIZED",
                    "Unauthorized",
                    "A valid Bearer access token is required.");
            },
            OnForbidden = async context =>
            {
                await WriteProblemAsync(
                    context.HttpContext,
                    StatusCodes.Status403Forbidden,
                    "FORBIDDEN",
                    "Forbidden",
                    "You do not have permission to perform this action.");
            }
        };
    });

// 4. Authorization policies + FallbackPolicy + resource handlers
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("VerifiedRestaurant", policy =>
        policy.RequireRole(UserRole.Restaurant.ToString())
              .RequireClaim("verified", "true"));

    options.AddPolicy("CanReadOrder", policy =>
        policy.Requirements.Add(new OrderReadRequirement()));

    options.AddPolicy("CanUpdateOrderStatus", policy =>
        policy.Requirements.Add(new OrderStatusUpdateRequirement()));

    options.AddPolicy("CanDeleteOrder", policy =>
        policy.Requirements.Add(new OrderOwnerOnlyRequirement()));

    options.AddPolicy("CanManageRestaurant", policy =>
        policy.Requirements.Add(new RestaurantOwnerRequirement()));
});

builder.Services.AddSingleton<IAuthorizationHandler, OrderOwnerHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, OrderRestaurantHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, OrderStatusRestaurantHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, OrderStatusCourierHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, OrderOwnerOnlyHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, RestaurantOwnerHandler>();

// 5. Rate limiting on auth and ordering with Retry-After header
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, cancellationToken) =>
    {
        var retryAfterSeconds = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter)
            ? ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString()
            : "60";

        context.HttpContext.Response.Headers["Retry-After"] = retryAfterSeconds;

        await WriteProblemAsync(
            context.HttpContext,
            StatusCodes.Status429TooManyRequests,
            "RATE_LIMIT_EXCEEDED",
            "Too Many Requests",
            $"Rate limit exceeded. Retry after {retryAfterSeconds} seconds.",
            cancellationToken);
    };

    options.AddFixedWindowLimiter("auth", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });

    options.AddFixedWindowLimiter("orders", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});

// 6. Named CORS origins from configuration
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 7. OpenAPI / Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Addis Eats API",
        Version = "v1",
        Description = "Hardened REST API for Addis Ababa restaurants, menus, orders, and JWT authentication."
    });

    options.AddServer(new OpenApiServer { Url = "http://localhost:5150", Description = "Local Development" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Canonical hardened pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.Map("/admin", adminApp =>
{
    adminApp.UseMiddleware<ApiKeyMiddleware>();
    adminApp.Run(async context =>
    {
        await context.Response.WriteAsJsonAsync(new
        {
            status = "Admin access granted",
            traceId = context.TraceIdentifier
        });
    });
});

app.MapControllers();
app.MapHub<OrderHub>("/hubs/orders");

app.Run();

static async Task WriteProblemAsync(
    HttpContext context,
    int statusCode,
    string code,
    string title,
    string detail,
    CancellationToken cancellationToken = default)
{
    var problem = new ProblemDetails
    {
        Status = statusCode,
        Title = title,
        Detail = detail,
        Instance = context.Request.Path
    };
    problem.Extensions["code"] = code;
    problem.Extensions["traceId"] = context.TraceIdentifier;

    context.Response.StatusCode = statusCode;
    context.Response.ContentType = "application/problem+json";

    await context.Response.WriteAsync(
        JsonSerializer.Serialize(problem, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }),
        cancellationToken);
}