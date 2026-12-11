## Notification Matrix

| Event | Recipient | Channel(s) | Triggered By | Idempotency Key | Failure Policy |
|---|---|---|---|---|---|
| `OrderPlaced` | Customer (order owner) | Email (`.eml`) + SMS | `POST /api/v1/orders` | `order-confirmed:{orderId}` | Retry 3× with exponential backoff; log error without failing the order |
| `OrderPlaced` | Restaurant (owner) | Email (`.eml`) | `POST /api/v1/orders` | `restaurant-new-order:{orderId}` | Retry 3× with exponential backoff; log error without failing the order |
| `OrderStatusChanged` (`Confirmed` / `OutForDelivery` / `Delivered`) | Customer (order owner) | SMS | `PATCH /api/v1/orders/{id}/status` | `order-status:{orderId}:{status}` | Best-effort; log warning on failure |
| `PasswordChanged` | Account owner | Email (`.eml`) | `POST /api/v1/auth/change-password` | `password-changed:{userId}:{timestamp}` | Retry 3×; log error on failure |