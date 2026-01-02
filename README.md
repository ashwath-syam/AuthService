# AuthService

A simple ASP.NET Core Web API demonstrating JWT-based authentication and authorization with in-memory user management.

---

## Features

- **User Registration:** Add new users with salted and hashed passwords.
- **JWT Authentication:** Login with username and password to receive a JWT token.
- **Role-based Authorization:** Admin-only endpoints using JWT roles.
- **In-Memory Storage:** Users are stored in memory for demonstration.
- **HTTP File:** Example requests for testing with [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) in VS Code.

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Visual Studio or VS Code

### Setup

#### 1. Clone the repository:
   ```sh
   git clone <repo-url>
   cd AuthService
   ```

#### 2. Restore dependencies:
   ```sh
   dotnet restore
   ```

#### 3. Run the application:
   ```sh
   dotnet run
   ```

   By default, the API runs on `http://localhost:5000`.

---

## Configuration

Edit `appsettings.json` for JWT settings:

```json
"Jwt": {
	"AccessTokenKey": "<your-secret-key>",
	"Issuer": "AuthService-STS",
	"Audience": "authservice-api",
	"AccessTokenExpirySeconds": 60
}
```

---

## Usage

### 1. Register a User

```http
POST http://localhost:5000/users
Content-Type: application/json

{
	"username": "John",
	"password": "Password"
}
```

### 2. Login and Get JWT Token

```http
POST http://localhost:5000/auth/login
Content-Type: application/json

{
	"username": "John",
	"password": "Password"
}
```

### 3. Access Protected Endpoints

Use the returned JWT token in the `Authorization` header:

```http
GET http://localhost:5000/users
Authorization: Bearer <your-jwt-token>
```

- Only users with the `Admin` role can access `/users` (get all users).

---

## Testing with REST Client

Use the provided `AuthService.http` file in VS Code with the REST Client extension to test all endpoints.

---

## Security Notes

- Passwords are salted and hashed before storage.
- JWT secret keys should be kept safe and not hardcoded in production.
- This app uses in-memory storage for demonstration; use a database for production.

---
