# Security Audit — AddisEats.Api (Week 13 Capstone)

## Six Threat-Model Questions

1. **BOLA / IDOR (Can a caller read or modify another user's or restaurant's resources?)**
   * **Finding:** Protected by resource-based handlers (`OrderOwnerHandler`, `OrderRestaurantHandler`, `OrderStatusRestaurantHandler`, `OrderOwnerOnlyHandler`, `RestaurantOwnerHandler`). Cross-account requests return `403 Forbidden` (`FORBIDDEN`).
2. **Mass Assignment / BOPLA (Can a caller set roles, customer IDs, paid flags, or totals?)**
   * **Finding:** `RegisterRequest` previously accepted `Role`, allowing self-registration as `Restaurant`.
   * **Fix:** Removed `Role` from `RegisterRequest` and hardcoded `UserRole.Customer` in `AuthService.Register`. Confirmed `CreateOrderRequest` has no `TotalEtb`, `CustomerId`, or `IsPaid` properties; hostile fields in JSON are ignored and computed/derived server-side.
3. **Broken Authentication & Brute Force (Are non-public endpoints protected and rate-limited?)**
   * **Finding:** `FallbackPolicy` required authentication, but auth and order endpoints had no rate limiting.
   * **Fix:** Added fixed-window rate limiters (`auth`: 5 req/min, `orders`: 10 req/min) returning `429 Too Many Requests` (`RATE_LIMIT_EXCEEDED`) with a `Retry-After` header.
4. **Unrestricted Resource Consumption (Can a caller send huge payloads or unbounded queries?)**
   * **Finding:** Request body size used Kestrel's default 30 MB limit and DTO collections lacked `[MaxLength]`.
   * **Fix:** Capped `MaxRequestBodySize` at `2 MB` (verified 10 MB body returns `413 Payload Too Large`), added `[MaxLength(30)]` on `CreateOrderRequest.Items` and `[MaxLength(10)]` on `RestaurantQuery.Areas`, and clamped all page sizes to `50`.
5. **Security Misconfiguration (Secrets, CORS, HSTS, Security Headers)**
   * **Finding:** `Jwt:Key` was committed in `appsettings.json`, CORS origins were hardcoded, HSTS was missing, `Server` header was exposed, and security headers were absent.
   * **Fix:** Rotated `Jwt:Key` and moved it to `dotnet user-secrets` (with startup fail-fast validation), loaded named CORS origins from `Cors:AllowedOrigins`, enabled `app.UseHsts()` outside Development, disabled Kestrel's `Server` header, and added `SecurityHeadersMiddleware` (`X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, `Content-Security-Policy: default-src 'none'; frame-ancestors 'none'`).
6. **Data Exposure in Responses & Logs**
   * **Finding:** Already protected. `ExceptionHandlingMiddleware` returns `500 ProblemDetails` with `traceId` and no stack trace; `AuditActionFilter` redacts complex bodies; JWTs contain only `sub`, `jti`, `name`, `role` (and `restaurant_id`/`verified` for restaurants).

## Verification Checklist
- [x] No secret in repository or `appsettings.json` (key rotated and stored in `dotnet user-secrets`)
- [x] No request body can bind `Role`, `CustomerId`, `TotalEtb`, or `IsPaid`
- [x] CORS names specific origins from configuration
- [x] `UseHsts()` enabled outside Development
- [x] Four security headers present and `Server` header removed
- [x] Request body (`2 MB`), collections (`[MaxLength]`), and page sizes (`<= 50`) capped
- [x] Auth and order endpoints rate-limited with `429` + `Retry-After`