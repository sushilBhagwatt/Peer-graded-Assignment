# User Management API

A RESTful API built with .NET 9 Minimal APIs for managing users with full CRUD operations.

## Features

- ✅ **Full CRUD Operations** - Create, Read, Update, and Delete users
- ✅ **RESTful Design** - Following REST principles and conventions
- ✅ **OpenAPI/Swagger Integration** - Automatic API documentation
- ✅ **In-Memory Storage** - Quick setup with sample data
- ✅ **Minimal API** - Clean, modern .NET approach
- ✅ **Dependency Injection** - Service-based architecture

## Tech Stack

- .NET 9.0
- ASP.NET Core Minimal APIs
- OpenAPI (Swagger)
- C# 12

## Project Structure

```
UserManagementAPI/
├── Models/
│   └── User.cs                 # User model with properties
├── Services/
│   └── UserService.cs          # In-memory user data service
├── Properties/
│   └── launchSettings.json     # Launch configuration
├── Program.cs                  # API endpoints and configuration
├── UserManagementAPI.http      # HTTP test requests
└── README.md                   # This file
```

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later

### Installation

1. Clone or navigate to the project directory:
   ```powershell
   cd "c:\Learning\.NET & C#\UserManagementAPI"
   ```

2. Restore dependencies:
   ```powershell
   dotnet restore
   ```

3. Build the project:
   ```powershell
   dotnet build
   ```

### Running the API

Start the application:
```powershell
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5005`
- **HTTPS**: `https://localhost:7114`
- **OpenAPI**: `http://localhost:5005/openapi/v1.json` (Development only)

## API Endpoints

### Base URL
```
http://localhost:5005/api
```

### Endpoints

| Method | Endpoint | Description | Request Body |
|--------|----------|-------------|--------------|
| GET | `/users` | Get all users | - |
| GET | `/users/{id}` | Get user by ID | - |
| POST | `/users` | Create a new user | User object |
| PUT | `/users/{id}` | Update existing user | User object |
| DELETE | `/users/{id}` | Delete user by ID | - |

## User Model

```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "+1234567890",
  "createdAt": "2025-12-11T10:30:00Z"
}
```

### Properties

- **id** (int): Auto-generated unique identifier
- **name** (string, required): User's full name
- **email** (string, required): User's email address
- **phoneNumber** (string, optional): User's phone number
- **createdAt** (DateTime): Auto-generated timestamp

## Usage Examples

### Get All Users
```http
GET http://localhost:5005/api/users
Accept: application/json
```

**Response:** `200 OK`
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "email": "john.doe@example.com",
    "phoneNumber": "+1234567890",
    "createdAt": "2025-12-11T10:00:00Z"
  },
  {
    "id": 2,
    "name": "Jane Smith",
    "email": "jane.smith@example.com",
    "phoneNumber": "+0987654321",
    "createdAt": "2025-12-11T10:00:00Z"
  }
]
```

### Get User by ID
```http
GET http://localhost:5005/api/users/1
Accept: application/json
```

**Response:** `200 OK`
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "+1234567890",
  "createdAt": "2025-12-11T10:00:00Z"
}
```

**Error Response:** `404 Not Found`
```json
{
  "message": "User with ID 1 not found."
}
```

### Create User
```http
POST http://localhost:5005/api/users
Content-Type: application/json

{
  "name": "Alice Johnson",
  "email": "alice.johnson@example.com",
  "phoneNumber": "+1122334455"
}
```

**Response:** `201 Created`
```json
{
  "id": 3,
  "name": "Alice Johnson",
  "email": "alice.johnson@example.com",
  "phoneNumber": "+1122334455",
  "createdAt": "2025-12-11T11:30:00Z"
}
```

### Update User
```http
PUT http://localhost:5005/api/users/1
Content-Type: application/json

{
  "name": "John Doe Updated",
  "email": "john.updated@example.com",
  "phoneNumber": "+9999999999"
}
```

**Response:** `200 OK`
```json
{
  "id": 1,
  "name": "John Doe Updated",
  "email": "john.updated@example.com",
  "phoneNumber": "+9999999999",
  "createdAt": "2025-12-11T10:00:00Z"
}
```

### Delete User
```http
DELETE http://localhost:5005/api/users/2
```

**Response:** `204 No Content`

## Testing the API

### Using the .http File

The project includes `UserManagementAPI.http` with pre-configured requests. In VS Code with the REST Client extension:

1. Open `UserManagementAPI.http`
2. Click "Send Request" above any request
3. View the response in the side panel

### Using PowerShell

**Get all users:**
```powershell
Invoke-RestMethod -Uri "http://localhost:5005/api/users" -Method Get
```

**Create a user:**
```powershell
$body = @{
    name = "Test User"
    email = "test@example.com"
    phoneNumber = "+1234567890"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5005/api/users" -Method Post -Body $body -ContentType "application/json"
```

### Using Swagger UI (if enabled)

Navigate to: `http://localhost:5005/swagger` (requires additional Swagger UI package)

## Development

### Adding Database Support

To replace in-memory storage with a real database:

1. Install Entity Framework Core:
   ```powershell
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.EntityFrameworkCore.Design
   ```

2. Create a `DbContext` class
3. Update `UserService` to use the DbContext
4. Add connection string to `appsettings.json`
5. Run migrations to create database schema

### Adding Validation

Install FluentValidation:
```powershell
dotnet add package FluentValidation.AspNetCore
```

## HTTP Status Codes

- **200 OK** - Successful GET/PUT request
- **201 Created** - Successful POST request
- **204 No Content** - Successful DELETE request
- **404 Not Found** - Resource not found
- **400 Bad Request** - Invalid request data (validation errors)

## Future Enhancements

- [ ] Database integration (SQL Server, PostgreSQL, etc.)
- [ ] Input validation with FluentValidation
- [ ] Authentication and Authorization (JWT)
- [ ] Pagination for GET all users
- [ ] Search and filtering capabilities
- [ ] Unit and integration tests
- [ ] Logging with Serilog
- [ ] Docker containerization
- [ ] API versioning

## Contributing

This is a learning project. Feel free to fork and experiment!

## License

This project is for educational purposes.

## Author

Created as part of .NET & C# learning journey.

---

**Last Updated:** December 11, 2025
