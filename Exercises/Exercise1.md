# Module 4 — Day 51 Exercises

## 1. What a server is
Think of a server like a dedicated restaurant kitchen that stays open 24/7. Whenever you open an app or visit a website on your phone, your device acts like a customer placing an order through a waiter. That order travels across the internet to the server, which stores all the ingredients—such as photos, videos, messages, and account details. The server finds exactly what you asked for, prepares it, and sends it straight back to your screen in a fraction of a second. Without servers quietly waiting in the background to answer requests from millions of people at once, the apps and websites you use every day would be completely empty.

---

## 2. Three browser network requests
*(Captured from opening `https://wikipedia.org` in Chrome DevTools → Network tab)*

| Request | Method | Full Path | Status Code | Request Body? |
| :--- | :--- | :--- | :--- | :--- |
| **1. Main HTML document** | `GET` | `https://wikipedia.org` | `200 OK` | No |
| **2. Wikipedia logo image** | `GET` | `https://wikipedia.orgportal/wikipedia.org/assets/img/Wikipedia-logo-v2.png` | `200 OK` | No |
| **3. Search typeahead API** | `GET` | `https://wikipedia.org` | `200 OK` | No |

---

## 3. Four request headers and four response headers
*(Using Request 1: `GET https://wikipedia.org`)*

### Request Headers (sent by the browser)
* **`Host: www.wikipedia.org`** — Tells the server which domain name the browser is trying to reach.
* **`User-Agent: Mozilla/5.0 ...`** — Identifies the browser type, version, and operating system making the request.
* **`Accept: text/html,application/xhtml+xml`** — Lists the content formats the browser can understand and prefers back.
* **`Accept-Language: en-US,en;q=0.9`** — Tells the server which human language the user prefers for the response.

### Response Headers (sent back by the server)
* **`Content-Type: text/html; charset=UTF-8`** — Tells the browser that the returned body is an HTML document encoded in UTF-8.
* **`Content-Length: 78432`** — Specifies the exact size of the response body in bytes so the browser knows when the download is complete.
* **`Cache-Control: s-maxage=3600, must-revalidate`** — Instructs browsers and CDNs how long they may store and reuse this response before checking for updates.
* **`Date: Sat, 28 Nov 2026 17:45:00 GMT`** — Records the exact timestamp when the server generated the response.

---

## 4. Full HTTP request by hand
```http
POST /api/restaurants/14/orders HTTP/1.1
Host: ://addiseats.com
Content-Type: application/json
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Accept: application/json

{
  "restaurantId": 14,
  "deliveryArea": "Bole",
  "paymentMethod": "TeleBirr",
  "items": [
    {
      "menuItemId": 7,
      "quantity": 2
    }
  ]
}
```

---

## 5. HTTP status codes and one-line justifications
* **(a) `200 OK`** — The `GET` request succeeded and the server is returning the requested list of restaurants in the response body.
* **(b) `201 Created`** — The `POST` request succeeded and resulted in a brand-new order resource being created on the server.
* **(c) `204 No Content`** — The order cancellation succeeded, and the server intentionally returns an empty body because no data needs to be sent back.
* **(d) `400 Bad Request`** — The client sent invalid input syntax/type (`"two"` as a string instead of a number), so the server cannot process the request.
* **(e) `401 Unauthorized`** — The request lacks valid authentication credentials because the bearer token has expired and needs renewal.
* **(f) `403 Forbidden`** — The courier is authenticated (the server knows who they are), but their role lacks permission to edit a restaurant's menu.
* **(g) `404 Not Found`** — Order `99999` does not exist on the server, so the requested resource URI cannot be found.
* **(h) `500 Internal Server Error`** — An unexpected server-side bug or unhandled exception prevented the server from fulfilling an otherwise valid request.

---

## 6. Public API contract & undocumented detail
**Chosen Public API:** OpenWeatherMap Current Weather API (`GET /data/2.5/weather`)

### Three things its contract promises
1. **Required inputs & authentication:** Passing valid `lat`, `lon`, and `appid` query parameters will authenticate your request for that geographic coordinate.
2. **Consistent JSON response schema:** On a `200 OK` response, it guarantees specific fields like `main.temp`, `weather.description`, and `wind.speed` in predictable data types.
3. **Standard error codes:** It promises to return `401` if the API key is invalid, `404` if the location cannot be found, and `429` if you exceed your plan's rate limit.

### One undocumented detail you would want to know before depending on it
* **Data freshness / update latency:** How frequently the underlying weather station readings are actually refreshed behind the scenes (e.g., every 10 minutes vs. every hour), since a `200 OK` response can return cached sensor readings without telling you how old they are.
