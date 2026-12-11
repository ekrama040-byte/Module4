## Request Pipeline Order (`Program.cs`)

1. `app.UseMiddleware<CorrelationIdMiddleware>();` — Runs first so every downstream middleware, log entry, error response, and controller shares the same `TraceIdentifier` and `X-Correlation-Id`.
2. `app.UseMiddleware<ExceptionHandlingMiddleware>();` — Wraps the rest of the pipeline so any unhandled exception from timing, routing, filters, or controllers is caught and returned as a safe `500 ProblemDetails` with the correlation ID.
3. `app.UseMiddleware<RequestTimingMiddleware>();` — Starts the timer after correlation and exception safety are established, measuring total execution time for every handled request and logging slow calls (>1000ms) at `Warning`.
4. `if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }` — Exposes OpenAPI docs only in development, before HTTPS redirection or auth blocks local Swagger access.
5. `app.UseHttpsRedirection();` — Redirects HTTP requests to HTTPS before CORS, authentication, or route execution.
6. `app.UseCors("Frontend");` — Applies CORS headers before authentication/authorization so preflight `OPTIONS` requests succeed for the React/Next.js frontend.
7. `app.Map("/admin", ...)` — Branches `/admin` requests into an isolated sub-pipeline guarded by `ApiKeyMiddleware` without affecting public `/api/v1/*` routes.
8. `app.UseAuthentication();` — Identifies the caller and populates `HttpContext.User` before authorization checks run.
9. `app.UseAuthorization();` — Evaluates `[Authorize]` policies against the authenticated `HttpContext.User` before invoking any controller action.
10. `app.MapControllers();` — Terminal routing step that dispatches matched requests through MVC model binding, action filters (`AuditActionFilter`), and controller actions.