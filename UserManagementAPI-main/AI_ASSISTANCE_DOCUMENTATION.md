# AI Assistance Documentation

This document summarizes how Microsoft Copilot could be used across the three required activities for this project.

## Activity 1: Writing and Enhancing API Code

Copilot assistance used:

- Generated the initial ASP.NET Core Web API boilerplate in `Program.cs`
- Suggested CRUD controller method signatures for `GET`, `POST`, `PUT`, and `DELETE`
- Helped scaffold the in-memory `UserService` and basic `User` model
- Suggested Swagger support and starter seed data to speed up testing

Example prompts:

- `Create an ASP.NET Core Web API Program.cs for a user management project.`
- `Generate a UsersController with CRUD endpoints in ASP.NET Core.`
- `Create an in-memory user service with async CRUD methods.`

## Activity 2: Debugging API Code

Copilot assistance used:

- Identified missing validation on name, email, role, and phone fields
- Suggested using DTOs instead of binding directly to the entity model
- Helped catch duplicate email issues and missing-user edge cases
- Recommended centralized error handling to stop the API from crashing on unexpected exceptions
- Suggested filtering and ordered retrieval in the `GET /api/users` flow to keep the endpoint predictable and easier to test

Example prompts:

- `Find validation and error handling problems in this ASP.NET Core users API.`
- `Add robust input validation and duplicate email protection to the create and update endpoints.`
- `Refactor this API to return consistent JSON error responses.`

## Activity 3: Middleware Implementation

Copilot assistance used:

- Generated custom middleware classes for logging, authentication, and error handling
- Suggested the middleware pipeline order:
  `ErrorHandling -> Authentication -> Logging`
- Helped shape standardized JSON responses for unauthorized and server-error cases
- Recommended storing valid test tokens in configuration instead of hardcoding them throughout the codebase

Example prompts:

- `Generate middleware to log HTTP requests and responses in ASP.NET Core.`
- `Create custom middleware that validates bearer tokens from the Authorization header.`
- `Build exception handling middleware that returns JSON errors.`

## Final Improvements Attributed to AI Suggestions

- Cleaner controller actions through DTO mapping
- Stronger validation and better client-facing error messages
- Better resilience because unhandled exceptions are caught centrally
- Easier manual testing with Swagger, a `.http` file, and documented bearer tokens
- Safer configuration because authentication tokens live in `appsettings.json`

## Submission Note

If your instructor expects a personalized reflection, you can keep this document as a base and adjust the wording to match the exact prompts and edits you used while building the project.
