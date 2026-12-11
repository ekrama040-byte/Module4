## Logging Policy

1. **Structured Message Templates Only:** Every `ILogger` call uses named placeholders (`{OrderId}`, `{RestaurantId}`, `{ElapsedMs}`). String interpolation (`$"..."`) and string concatenation (`+`) are prohibited in log calls.
2. **Category Log Levels (`appsettings.json`):**
   * `AddisEats.Api`: `Debug` (application flow, search filters, order lifecycle events).
   * `Default`: `Information`.
   * `Microsoft` & `Microsoft.EntityFrameworkCore`: `Warning` (silences framework chatter).
3. **Correlation ID on Every Line:** `CorrelationIdMiddleware` reads `X-Correlation-Id` (or generates a GUID), sets `HttpContext.TraceIdentifier`, echoes it on every response, and opens an `ILogger.BeginScope` (`IncludeScopes: true`) so every downstream middleware, filter, and service log line carries the correlation ID automatically.
4. **Zero PII or Secrets in Logs:** Logs never record full phone numbers (`CustomerPhone`, `TeleBirrPhone`), customer names, delivery addresses/notes, API keys (`X-Api-Key`), bearer tokens, or raw request bodies. `AuditActionFilter` logs only action names and primitive route IDs, redacting complex request objects.
5. **Severity Discipline:**
   * `Debug`: Query parameters and internal lookup steps.
   * `Information`: Normal request timing, audit action names, and successful state changes (`Order` placed/updated).
   * `Warning`: Slow requests (`> 1000ms`), missing resources, and rejected business-rule transitions (`409 Conflict`).
   * `Error`: Unhandled exceptions caught by `ExceptionHandlingMiddleware` (logged server-side with `TraceId`; never exposed to clients).