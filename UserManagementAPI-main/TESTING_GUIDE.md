# Testing Guide

Use Postman, VS Code REST Client, or `curl` to test the API after starting the project.

## Base URL

- HTTP: `http://localhost:5125`
- HTTPS: `https://localhost:7243`

## Test Token

Use one of these bearer tokens:

- `techhive-admin-token`
- `techhive-hr-token`
- `techhive-it-token`
- `test-token-123`

Example header:

```http
Authorization: Bearer techhive-admin-token
```

## Suggested Test Cases

### 1. Public health check

```http
GET /api/health
```

Expected result:

- `200 OK`
- JSON response with service status

### 2. Get all users

```http
GET /api/users
Authorization: Bearer techhive-admin-token
```

Expected result:

- `200 OK`
- seeded users returned

### 3. Get user by valid id

```http
GET /api/users/1
Authorization: Bearer techhive-admin-token
```

Expected result:

- `200 OK`

### 4. Get user by missing id

```http
GET /api/users/999
Authorization: Bearer techhive-admin-token
```

Expected result:

- `404 Not Found`
- consistent JSON error body

### 5. Create a valid user

```json
{
  "name": "Jordan Lee",
  "email": "jordan.lee@techhive.com",
  "role": "User",
  "phoneNumber": "+1-555-0199",
  "isActive": true
}
```

Expected result:

- `201 Created`
- `Location` header with new resource URL

### 6. Create an invalid user

Use an empty name or bad email.

```json
{
  "name": "",
  "email": "bad-email",
  "role": "User"
}
```

Expected result:

- `400 Bad Request`
- validation error details in JSON

### 7. Create a duplicate email

Reuse `ava.thompson@techhive.com`.

Expected result:

- `409 Conflict`

### 8. Update a user

```http
PUT /api/users/2
Authorization: Bearer techhive-admin-token
```

Body:

```json
{
  "name": "Daniel Kim",
  "email": "daniel.kim@techhive.com",
  "role": "Manager",
  "phoneNumber": "+1-555-0102",
  "isActive": false
}
```

Expected result:

- `200 OK`

### 9. Delete a user

```http
DELETE /api/users/3
Authorization: Bearer techhive-admin-token
```

Expected result:

- `204 No Content`

### 10. Missing token

Call `GET /api/users` without `Authorization`.

Expected result:

- `401 Unauthorized`

### 11. Invalid token

Use `Authorization: Bearer not-valid`.

Expected result:

- `401 Unauthorized`

## Middleware Validation

Check the console output while the API is running:

- Logging middleware should log request method, path, status code, and response time.
- Authentication middleware should block invalid tokens before controller execution.
- Error handling middleware should return JSON instead of crashing the API.
