## Notification Matrix

| Event | Recipient | Channel(s) | Triggered By | Idempotency Key | Failure Policy |
|---|---|---|---|---|---|
| `OrderPlaced` | Customer (order owner) | Email (`.eml`) + SMS | `POST /api/v1/orders` | `order-confirmed:{orderId}` | Retry 3× with exponential backoff; log error without failing the order |
| `OrderPlaced` | Restaurant (owner) | Email (`.eml`) | `POST /api/v1/orders` | `restaurant-new-order:{orderId}` | Retry 3× with exponential backoff; log error without failing the order |
| `OrderStatusChanged` (`Confirmed` / `OutForDelivery` / `Delivered`) | Customer (order owner) | SMS | `PATCH /api/v1/orders/{id}/status` | `order-status:{orderId}:{status}` | Best-effort; log warning on failure |
| `PasswordChanged` | Account owner | Email (`.eml`) | `POST /api/v1/auth/change-password` | `password-changed:{userId}:{timestamp}` | Retry 3×; log error on failure |
## Order-Confirmed SMS

**English (GSM-7):**
> `Addis Eats: Order #1042 from Yod Abyssinia is confirmed. Total: ETB 370.00. Placed: 19:45 EAT. Track status in the app.`

* **Character count:** `118` characters (fits in **1 SMS segment**, which allows up to 160 characters in GSM-7).
* **What happens in Amharic:** Because Amharic uses Ethiopic Unicode characters outside the GSM-7 alphabet, the SMS switches to UCS-2/UTF-16 encoding, which drops the single-segment limit from **160 characters to 70 characters** (and 67 characters per segment if split into a multi-part SMS), so a 118-character Amharic message is billed as **2 SMS segments**.
## Scaling SignalR Across Multiple Instances

If two instances of `AddisEats.Api` run behind a load balancer, SignalR's default in-memory group store breaks real-time delivery. A customer's WebSocket connection may be held open by Instance A (joining group `order:1` in Instance A's memory), while the courier's `PATCH /api/v1/orders/1/status` request lands on Instance B. When Instance B calls `_hubContext.Clients.Group("order:1").SendAsync(...)`, it only checks its own in-memory connections and never reaches the customer connected to Instance A.

The fix is a **SignalR backplane** (typically **Redis Backplane** via `Microsoft.AspNetCore.SignalR.StackExchangeRedis`, or a managed service like **Azure SignalR Service**). With a backplane, every API instance publishes group messages to a shared pub/sub channel so whichever instance holds the customer's active WebSocket connection receives the broadcast and forwards it to the client.