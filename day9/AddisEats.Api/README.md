## Request Pipeline Order (`Program.cs`)

| Order | Middleware / Component | Purpose |
|---|---|---|
| 1 | `ExceptionHandlingMiddleware` | Outermost safety net; catches unhandled exceptions and returns `500 ProblemDetails` with `traceId` and no stack trace. |
| 2 | `CorrelationIdMiddleware` | Reads `X-Correlation-Id` (or generates one), sets `HttpContext.TraceIdentifier`, echoes it on every response, and opens a logging scope. |
| 3 | `RequestTimingMiddleware` | Times the full downstream request and logs method, path, status, elapsed ms, and correlation ID (`Warning` above `1000ms`). |
| 4 | `UseSwagger` / `UseSwaggerUI` | Serves OpenAPI docs in Development only. |
| 5 | `UseHttpsRedirection` | Enforces HTTPS before CORS and endpoint execution. |
| 6 | `UseCors("Frontend")` | Handles browser CORS headers and preflight `OPTIONS` requests before auth. |
| 7 | `// app.UseRateLimiter();` | *(Commented — future)* Throttles excess traffic before auth and controller work. |
| 8 | `// app.UseAuthentication();` | *(Commented — future)* Parses tokens and populates `HttpContext.User`. |
| 9 | `// app.UseAuthorization();` | *(Commented — future)* Enforces `[Authorize]` policies using `HttpContext.User`. |
| 10 | `app.Map("/admin", ...)` | Isolated branch guarded by `ApiKeyMiddleware`, short-circuiting with `401` when `X-Api-Key` is missing/invalid. |
| 11 | `app.MapControllers()` | Terminal MVC routing, model binding, `AuditActionFilter`, and controller execution. |

## Pipeline Ordering Log Output

### Correct Order (`CorrelationIdMiddleware` before `RequestTimingMiddleware`)
```text
info: AddisEats.Api.Filters.AuditActionFilter[0]
      AUDIT Action=AddisEats.Api.Controllers.RestaurantsController.Search (AddisEats.Api) Arguments={"query":{"Area":null,"Areas":null,"MaxFeeEtb":null,"Page":1,"Limit":5}} TraceId=demo-trace-001
info: AddisEats.Api.Middleware.RequestTimingMiddleware[0]
      Request GET /api/v1/restaurants responded 200 in 12ms [CorrelationId: demo-trace-001]