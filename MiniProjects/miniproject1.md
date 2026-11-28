# Addis Eats API — Endpoint Contract (`v1`)

Base path: `/api/v1`

| Method | Path | Purpose | Success Code | Likely Failure Code |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/users` | Register a new customer, restaurant owner, or courier account. | `201 Created` | `400 Bad Request` (invalid input or duplicate email) |
| `POST` | `/api/v1/sessions` | Authenticate user credentials and issue an access token. | `201 Created` | `401 Unauthorized` (invalid email or password) |
| `DELETE` | `/api/v1/sessions/current` | Revoke the active session and sign the current user out. | `204 No Content` | `401 Unauthorized` (missing or expired token) |
| `GET` | `/api/v1/restaurants` | List active restaurants, optionally filtered by `?area=Bole&cuisine=Ethiopian`. | `200 OK` | `400 Bad Request` (invalid query filter parameter) |
| `GET` | `/api/v1/restaurants/{restaurantId}` | Retrieve full details and operating hours for a single restaurant. | `200 OK` | `404 Not Found` (restaurant ID does not exist) |
| `POST` | `/api/v1/restaurants` | Create a new restaurant listing under an authenticated owner account. | `201 Created` | `403 Forbidden` (caller does not have owner role) |
| `PATCH` | `/api/v1/restaurants/{restaurantId}` | Update partial details (such as open status or address) of a restaurant. | `200 OK` | `403 Forbidden` (caller does not own this restaurant) |
| `GET` | `/api/v1/restaurants/{restaurantId}/menu-items` | List all available dishes for a restaurant, optionally filtered by `?category=drinks`. | `200 OK` | `404 Not Found` (restaurant ID does not exist) |
| `POST` | `/api/v1/restaurants/{restaurantId}/menu-items` | Add a new dish with price and description to a restaurant's menu. | `201 Created` | `400 Bad Request` (negative price or missing dish name) |
| `PATCH` | `/api/v1/restaurants/{restaurantId}/menu-items/{itemId}` | Update price, availability, or details of an existing menu item. | `200 OK` | `404 Not Found` (restaurant or menu item ID not found) |
| `DELETE` | `/api/v1/restaurants/{restaurantId}/menu-items/{itemId}` | Remove a discontinued dish from a restaurant's menu. | `204 No Content` | `403 Forbidden` (caller does not own this restaurant) |
| `POST` | `/api/v1/orders` | Place a new food order with selected menu items and delivery address. | `201 Created` | `400 Bad Request` (empty cart or invalid quantity) |
| `GET` | `/api/v1/orders` | List orders for the current user, optionally filtered by `?status=preparing`. | `200 OK` | `401 Unauthorized` (missing or expired token) |
| `GET` | `/api/v1/orders/{orderId}` | Retrieve item breakdown, total cost, and delivery status for one order. | `200 OK` | `404 Not Found` (order ID does not exist) |
| `PATCH` | `/api/v1/orders/{orderId}` | Update an order's lifecycle status (e.g., cancelled by customer or delivered by courier). | `200 OK` | `409 Conflict` (cannot cancel an order already out for delivery) |
| `POST` | `/api/v1/orders/{orderId}/payments` | Initiate a TeleBirr or Chapa payment transaction for an unpaid order. | `201 Created` | `402 Payment Required` (payment gateway declined transaction) |
| `GET` | `/api/v1/orders/{orderId}/payments/{paymentId}` | Check the verification status and receipt reference of a payment. | `200 OK` | `404 Not Found` (payment or order ID does not exist) |
