## Permission Matrix

| Endpoint | Anonymous | Customer | Restaurant | Courier | Notes |
|---|---|---|---|---|---|
| `GET /api/v1/restaurants` | Allow | Allow | Allow | Allow | Public browse (`[AllowAnonymous]`) |
| `GET /api/v1/restaurants/{id}` | Allow | Allow | Allow | Allow | Public browse (`[AllowAnonymous]`) |
| `GET /api/v1/restaurants/{id}/menu-items` | Allow | Allow | Allow | Allow | Public browse (`[AllowAnonymous]`) |
| `POST /api/v1/restaurants/{id}/menu-items` | `401` | `403` | Allow (Verified) | `403` | `[Authorize(Roles = "Restaurant")]` / `VerifiedRestaurant` |
| `POST /api/v1/auth/register` | Allow | Allow | Allow | Allow | Public auth (`[AllowAnonymous]`) |
| `POST /api/v1/auth/login` | Allow | Allow | Allow | Allow | Public auth (`[AllowAnonymous]`) |
| `POST /api/v1/auth/refresh` | Allow | Allow | Allow | Allow | Public auth (`[AllowAnonymous]`) |
| `POST /api/v1/auth/logout` | Allow | Allow | Allow | Allow | Public auth (`[AllowAnonymous]`) |
| `POST /api/v1/auth/change-password` | `401` | Allow (self) | Allow (self) | Allow (self) | Authenticated user only |
| `POST /api/v1/orders` | `401` | Allow | `403` | `403` | Customers place orders |
| `GET /api/v1/orders/{id}` | `401` | Owner only (`403` others) | Target restaurant only (`403` others) | `403` | Resource-based (`OrderReadRequirement`) |
| `PATCH /api/v1/orders/{id}/status` | `401` | `403` | Allow | Allow | Restaurant/Courier update delivery status |
| `DELETE /api/v1/orders/{id}` | `401` | Owner only | `403` | `403` | Authenticated customer cancels/deletes |