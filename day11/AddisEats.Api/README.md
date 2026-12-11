## Authentication (JWT + Opaque Refresh Tokens)

> **Security Note (Temporary Signing Key):** `Jwt:Key` is currently stored in `appsettings.json` for local Week 13 development only. It is flagged as **temporary** and will be moved out of source control into `dotnet user-secrets` / environment variables on Day 63.

* **Access Token:** 15-minute HS256 JWT carrying only `sub`, `jti`, `name`, and `role` (no phone number or personal contact data).
* **Validation:** `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`, and `ValidateIssuerSigningKey` are all enabled with `ClockSkew = 30s`.
* **Refresh Token:** 14-day opaque random token stored server-side with `ExpiresAtUtc`, `IsRevoked`, and `ReplacedBy`. Single-use rotation revokes the old token on refresh; presenting a revoked token revokes all active sessions for that user.
* **Password Change:** `POST /api/v1/auth/change-password` revokes every active refresh token for the user.

| Verb | Path | Auth | Success | Failure |
|---|---|---|---|---|
| `POST` | `/api/v1/auth/register` | Public | `201 Created` (`UserDto`) | `400`, `409` (`PHONE_ALREADY_REGISTERED`) |
| `POST` | `/api/v1/auth/login` | Public | `200 OK` (`AuthTokensDto`) | `400`, `401` (`INVALID_CREDENTIALS`) |
| `POST` | `/api/v1/auth/refresh` | Public | `200 OK` (`AuthTokensDto`) | `401` (`INVALID_REFRESH_TOKEN`, `REFRESH_TOKEN_EXPIRED`, `REFRESH_TOKEN_REUSED`) |
| `POST` | `/api/v1/auth/logout` | Public | `204 No Content` | `401` (`INVALID_REFRESH_TOKEN`) |
| `POST` | `/api/v1/auth/change-password` | `[Authorize]` | `204 No Content` | `400`, `401` |
| `GET/POST/PATCH/DELETE` | `/api/v1/orders/*` | `[Authorize]` | `200` / `201` / `204` | `401` (`UNAUTHORIZED`), `400`, `404`, `409` |