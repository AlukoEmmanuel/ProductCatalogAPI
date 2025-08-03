# ProductCatalogAPI

A minimal .NET 6 Web API for product catalog management with JWT authentication and role-based authorization. Includes in-memory users and products, and a built-in Swagger UI for easy testing.

## Features
- **JWT-based authentication**: Secure login at `/login` endpoint.
- **Role-based authorization**: Supports `admin`, `support`, and `user` roles.
- **In-memory data**: No database required; users and products are stored in memory.
- **Product management**:
  - `GET /products`: List all products (any authenticated user)
  - `PUT /products/{id}`: Update a product (admin only)
  - `DELETE /products/{id}`: Delete a product (admin only)
- **Swagger UI**: Interactive API documentation at `/swagger`.

## Getting Started

### Prerequisites
- [.NET 6 SDK or later](https://dotnet.microsoft.com/download)

### Running the API
```sh
# Restore dependencies
 dotnet restore
# Build the project
 dotnet build
# Run the API
 dotnet run
```

Visit [http://localhost:5244/](http://localhost:5244/) to access Swagger UI.

## Authentication & Authorization

### In-Memory Users
| Username | Password     | Role   |
|----------|-------------|--------|
| admin    | adminpass   | admin  |
| support  | supportpass | support|
| user     | userpass    | user   |

### Login
- **Endpoint:** `POST /login`
- **Body:**
```json
{
  "username": "admin",
  "password": "adminpass"
}
```
- **Response:**
```json
{
  "token": "<JWT_TOKEN>"
}
```

### Using JWT in Requests
Add the following header to requests that require authentication:
```
Authorization: Bearer <JWT_TOKEN>
```

## Example Requests (with Postman)
1. **Login:**
   - POST `http://localhost:5244/login`
   - Body: `{ "username": "admin", "password": "adminpass" }`
2. **Get Products:**
   - GET `http://localhost:5244/products`
   - Header: `Authorization: Bearer <JWT_TOKEN>`
3. **Update Product:**
   - PUT `http://localhost:5244/products/1`
   - Header: `Authorization: Bearer <JWT_TOKEN>` (admin only)
   - Body: `{ "id": 1, "name": "Laptop", "price": 1100.00, "stock": 8 }`
4. **Delete Product:**
   - DELETE `http://localhost:5244/products/1`
   - Header: `Authorization: Bearer <JWT_TOKEN>` (admin only)

## Notes
- All code is in `Program.cs` for simplicity.
- For production, use a secure key and persistent storage.

---

## License
MIT
