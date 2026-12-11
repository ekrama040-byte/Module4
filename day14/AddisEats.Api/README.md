| `POST` | `/api/v1/menu-items/{id}/photo` | `id:int` | `multipart/form-data` (`file`, max 5 MB; `VerifiedRestaurant` + `CanManageRestaurant`) | `201 Created` (`Location` header) | `400` (`FILE_EMPTY`, `INVALID_FILE_EXTENSION`, `INVALID_CONTENT_TYPE`, `INVALID_FILE_SIGNATURE`), `401`, `403`, `404` (`MENU_ITEM_NOT_FOUND`), `413` (`FILE_TOO_LARGE`) |
| `GET` | `/api/v1/menu-items/{id}/photo` | `id:int` | Public (`[AllowAnonymous]`, `Cache-Control: public, max-age=86400`) | `200 OK` (image stream) | `404` (`PHOTO_NOT_FOUND`) |
| `POST` | `/api/v1/orders/{id}/delivery-photo` | `id:int` | `multipart/form-data` (`file`, max 5 MB; `Courier` role, `Cache-Control: private, no-store`) | `201 Created` (`Location` header) | `400`, `401`, `403`, `404` (`ORDER_NOT_FOUND`), `413` (`FILE_TOO_LARGE`) |
| `GET` | `/api/v1/orders/{id}/delivery-photo` | `id:int` | `CanReadOrder` or `Courier` (`Cache-Control: private, no-store`) | `200 OK` (image stream) | `401`, `403`, `404` (`ORDER_NOT_FOUND`, `PHOTO_NOT_FOUND`) |
| `FILE_EMPTY` | `400 Bad Request` | Empty file | Uploaded file is missing or 0 bytes |
| `FILE_TOO_LARGE` | `413 Payload Too Large` | File too large | Uploaded file exceeds 5 MB limit |
| `INVALID_FILE_EXTENSION` | `400 Bad Request` | Invalid file extension | Extension is not `.jpg`, `.jpeg`, `.png`, or `.webp` |
| `INVALID_CONTENT_TYPE` | `400 Bad Request` | Invalid content type | `Content-Type` is not `image/jpeg`, `image/png`, or `image/webp` |
| `INVALID_FILE_SIGNATURE` | `400 Bad Request` | Invalid file signature | File magic bytes do not match JPEG, PNG, or WebP |
| `PHOTO_NOT_FOUND` | `404 Not Found` | Photo not found | No photo has been uploaded for the menu item or order |