# UserManagementAPI

`UserManagementAPI` is an ASP.NET Core Web API built for the TechHive Solutions user management scenario. It includes CRUD endpoints, validation, debugging-focused improvements, and custom middleware for logging, error handling, and token authentication.

## Features

- CRUD endpoints for users: `GET`, `POST`, `PUT`, and `DELETE`
- Input validation for names, email addresses, roles, and phone numbers
- Global JSON error responses for validation issues, duplicate emails, missing users, and unexpected failures
- Token-based request authentication through custom middleware
- Request and response logging middleware
- In-memory user store with starter seed data for demo and testing
- Swagger enabled in development

## Project Structure

- `Controllers/UsersController.cs`: main CRUD API
- `Controllers/HealthController.cs`: public health endpoint
- `Controllers/StatusController.cs`: public status endpoint
- `DTOs/`: request models for create and update operations
- `Middleware/`: logging, authentication, and error handling middleware
- `Models/`: domain model and API error model
- `Options/TokenAuthOptions.cs`: authentication configuration
- `Services/UserService.cs`: in-memory business logic and data access

## Endpoints

Public endpoints:

- `GET /api/health`
- `GET /api/status`
- `GET /swagger` in development

Protected endpoints:

- `GET /api/users`
- `GET /api/users/{id}`
- `POST /api/users`
- `PUT /api/users/{id}`
- `DELETE /api/users/{id}`

Optional query filters on `GET /api/users`:

- `search`
- `role`
- `isActive`

## Authentication

Protected endpoints require an `Authorization` header using the `Bearer` scheme.

Example:

```http
Authorization: Bearer techhive-admin-token
```

Default test tokens are stored in `appsettings.json`:

- `techhive-admin-token`
- `techhive-hr-token`
- `techhive-it-token`
- `test-token-123`

## Example Requests

Create a user:

```json
{
  "name": "Jordan Lee",
  "email": "jordan.lee@techhive.com",
  "role": "User",
  "phoneNumber": "+1-555-0199",
  "isActive": true
}
```

Update a user:

```json
{
  "name": "Jordan Lee",
  "email": "jordan.lee@techhive.com",
  "role": "Manager",
  "phoneNumber": "+1-555-0199",
  "isActive": true
}
```

## Running the API

1. Install the .NET 8 SDK.
2. Open a terminal in the `UserManagementAPI` folder.
3. Run `dotnet restore`.
4. Run `dotnet run`.
5. Open Swagger or use Postman with the included token.

## Activity Alignment

This codebase covers the three assignment phases:

- Activity 1: project setup and CRUD API generation
- Activity 2: validation, duplicate-email handling, missing-user handling, and safer error responses
- Activity 3: middleware for logging, authentication, and centralized exception handling
