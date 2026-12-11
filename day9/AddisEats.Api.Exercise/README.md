# AddisEats.Api

ASP.NET Core Web API for Addis Eats following a unified REST design: lowercase plural hyphenated noun routes, identifiers in the path, filters in the query, capped pagination (`limit <= 50`), and RFC 7807 `ProblemDetails` for every error.

## Design Rules

* **Paths:** Lowercase, plural, hyphenated nouns; nesting capped at two levels. No verb appears in any path.
* **Status Codes:** `200 OK` (reads/updates), `201 Created` (creates with `Location` header), `204 No Content` (deletes). Empty collections return `200 OK` with `items: []`, never `404`.
* **Pagination Cap:** `limit` defaults to `10` and is capped at `50` on all collection endpoints.
* **Unknown Query Parameters:** Rejected with `400 Bad Request` (`UNKNOWN_QUERY_PARAMETER`).
* **Error Shape:** Every `4xx` and `5xx` response returns RFC 7807 `ProblemDetails` with a machine-readable `code` extension.

## Route Table

| Verb | Path | Constraints | Query / Body | Success | Failure |
|---|---|---|---|---|---|
| `GET` | `/api/v1/restaurants` | None | Query: `area`, `areas`, `maxFeeEtb`, `page` (default `1`), `limit` (default `10`, max `50`) | `200 OK` (`PagedResponse<RestaurantDto>`) | `400 Bad Request` (`UNKNOWN_QUERY_PARAMETER`, `INVALID_MAX_FEE`), `500 Internal Server Error` |
| `GET` | `/api/v1/restaurants/{id}` | `id:int` | None | `200 OK` (`RestaurantDto`) | `404 Not Found` (`RESTAURANT_NOT_FOUND` or non-int `id`), `500 Internal Server Error` |
| `GET` | `/api/v1/restaurants/{id}/menu-items` | `id:int` | Query: `page` (default `1`), `limit` (default `10`, max `50`) | `200 OK` (`PagedResponse<MenuItemDto>`, `items: []` if empty) | `400 Bad Request` (`UNKNOWN_QUERY_PARAMETER`), `404 Not Found` (`RESTAURANT_NOT_FOUND`), `500 Internal Server Error` |
| `GET` | `/api/v1/orders/{id}` | `id:int` | None | `200 OK` (`OrderDto`) | `404 Not Found` (`ORDER_NOT_FOUND` or non-int `id`), `500 Internal Server Error` |
| `POST` | `/api/v1/orders` | None | Body: `{ restaurantId, customerName, totalEtb, deliveryNotes? }` | `201 Created` (`OrderDto` + `Location` header) | `400 Bad Request` (`CUSTOMER_NAME_REQUIRED`, `INVALID_ORDER_TOTAL`, `UNKNOWN_RESTAURANT_REFERENCE`), `415 Unsupported Media Type`, `500 Internal Server Error` |
| `PATCH` | `/api/v1/orders/{id}/status` | `id:int` | Body: `{ status }` | `200 OK` (`OrderDto`) | `400 Bad Request` (invalid enum), `404 Not Found` (`ORDER_NOT_FOUND`), `409 Conflict` (`INVALID_ORDER_STATUS_TRANSITION`), `500 Internal Server Error` |
| `DELETE` | `/api/v1/orders/{id}` | `id:int` | None | `204 No Content` | `404 Not Found` (`ORDER_NOT_FOUND` or non-int `id`), `500 Internal Server Error` |

## Error Catalogue

| Error Code | HTTP Status | Title | When It Occurs |
|---|---|---|---|
| `RESTAURANT_NOT_FOUND` | `404 Not Found` | Restaurant not found | Restaurant ID does not exist |
| `ORDER_NOT_FOUND` | `404 Not Found` | Order not found | Order ID does not exist |
| `INVALID_MAX_FEE` | `400 Bad Request` | Invalid maxFeeEtb value | `maxFeeEtb` query parameter is negative |
| `UNKNOWN_QUERY_PARAMETER` | `400 Bad Request` | Unknown query parameter | Unrecognized query parameter sent on a collection endpoint |
| `CUSTOMER_NAME_REQUIRED` | `400 Bad Request` | Customer name is required | `POST /api/v1/orders` with blank `customerName` |
| `INVALID_ORDER_TOTAL` | `400 Bad Request` | Invalid order total | `POST /api/v1/orders` with `totalEtb <= 0` |
| `UNKNOWN_RESTAURANT_REFERENCE` | `400 Bad Request` | Unknown restaurant | `POST /api/v1/orders` with non-existent `restaurantId` |
| `INVALID_ORDER_STATUS_TRANSITION` | `409 Conflict` | Invalid order status transition | Attempting to cancel an order already marked `Delivered` |
| `INTERNAL_SERVER_ERROR` | `500 Internal Server Error` | Internal server error | Unhandled server exception |