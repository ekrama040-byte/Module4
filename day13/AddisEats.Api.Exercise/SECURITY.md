# Security Threat Model — AddisEats.Api (Pre-Fix Audit)

1. **Can a caller read or modify another user's or restaurant's resources (BOLA / IDOR)?**
   * **Status:** Already protected. Resource-based handlers (`OrderOwnerHandler`, `OrderRestaurantHandler`, `OrderStatusRestaurantHandler`, `OrderOwnerOnlyHandler`, `RestaurantOwnerHandler`) enforce ownership on `GET`, `PATCH`, `DELETE /api/v1/orders/{id}` and `POST /api/v1/restaurants/{id}/menu-items`, returning `403 Forbidden`.
2. **Can a caller escalate privileges or overwrite server-controlled fields (Mass Assignment / BOPLA)?**
   * **Status:** **Vulnerable on `/api/v1/auth/register`.** `RegisterRequest` currently accepts `Role`, allowing anyone to register as `Restaurant` or `Courier`. `CreateOrderRequest` is already safe because `TotalEtb` and `CustomerId` are not on the DTO.
3. **Can an unauthenticated caller reach non-public endpoints or brute-force auth (Broken Auth / Rate Limiting)?**
   * **Status:** Partially protected. `FallbackPolicy` requires authentication everywhere except `[AllowAnonymous]` browse/auth routes, but there is **no rate limiting** on `/api/v1/auth/*` or `/api/v1/orders`, leaving login and order placement open to brute-force and spam.
4. **Can a caller exhaust server resources with oversized payloads or unbounded queries (Unrestricted Resource Consumption)?**
   * **Status:** Partially protected. `limit` is clamped to `50` on restaurants/menus, but Kestrel's default `30 MB` request body limit is too large, and `CreateOrderRequest.Items` and `RestaurantQuery.Areas` lack `[MaxLength]`.
5. **Are secrets, headers, or CORS misconfigured (Security Misconfiguration)?**
   * **Status:** **Vulnerable.** `Jwt:Key` is committed in `appsettings.json`, CORS origins are hardcoded in `Program.cs` instead of read from configuration, Kestrel exposes the `Server` header, and security response headers (`X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Content-Security-Policy`) are missing.
6. **Do error responses or logs leak sensitive data (Improper Inventory / Data Exposure)?**
   * **Status:** Already protected. `ExceptionHandlingMiddleware` returns `500 ProblemDetails` with `traceId` and no stack trace, `AuditActionFilter` redacts complex bodies, and JWTs omit phone numbers and passwords.