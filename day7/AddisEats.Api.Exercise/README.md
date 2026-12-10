## Complete Route Table

| Method | Path | Purpose | Success Code | Failure Codes |
|---|---|---|---|---|
| `GET` | `/api/v1/restaurants` | List and filter restaurants (`area`, `areas`, `maxFeeEtb`, `page`, `limit`) | `200 OK` | `400 Bad Request` (invalid query param type or unknown param if rejected), `500 Internal Server Error` |
| `GET` | `/api/v1/restaurants/{id:int}` | Fetch a single restaurant by ID | `200 OK` | `404 Not Found` (unknown ID or non-int segment), `500 Internal Server Error` |
| `GET` | `/api/v1/restaurants/{id:int}/menu` | Fetch menu items for a restaurant | `200 OK` | `404 Not Found` (unknown restaurant ID or non-int segment), `500 Internal Server Error` |
| `GET` | `/api/v1/orders/{id:int}` | Fetch a single order by ID | `200 OK` | `404 Not Found` (unknown order ID or non-int segment), `500 Internal Server Error` |
| `POST` | `/api/v1/orders` | Create a new order | `201 Created` | `400 Bad Request` (missing fields, `totalEtb <= 0`, unknown restaurant), `415 Unsupported Media Type`, `500 Internal Server Error` |
| `PATCH` | `/api/v1/orders/{id:int}/status` | Update an order's lifecycle status | `200 OK` | `400 Bad Request` (invalid status enum), `404 Not Found` (unknown order ID or non-int segment), `409 Conflict` (invalid state transition, e.g., cancelling a delivered order), `500 Internal Server Error` |