# Middleware in ASP.NET Core 8 — Beginner to Practical

A small, runnable project to understand middleware in simple words.

## 1. What is middleware?

Think of an office building. Before a visitor reaches an employee, they may pass the security desk, reception and floor entry. Each desk checks something and then lets the visitor continue.

An ASP.NET Core request works similarly. Middleware is a component in the HTTP request pipeline. It can:
- inspect or change the request;
- do work before the next component;
- call the next middleware;
- inspect or change the response after the next component finishes;
- stop the pipeline and return a response itself.

Example: logging middleware records the URL, exception middleware handles errors, and authentication middleware identifies the caller.

## 2. The most important line

```csharp
await _next(context);
```

- `context` is the current HTTP request/response information.
- `_next` represents the next middleware in the pipeline.
- Calling `_next` passes control onward.
- Not calling `_next` short-circuits the pipeline: later middleware/endpoints do not run.

Middleware runs in registration order on the request path. After `await _next(context)` completes, code after it runs on the way back (response path).

## 3. Project structure

```text
MiddlewareLearning/
├── Middleware/
│   ├── RequestLoggingMiddleware.cs
│   ├── GlobalExceptionMiddleware.cs
│   ├── ApiKeyMiddleware.cs
│   └── AddResponseHeaderMiddleware.cs
├── Controllers/
│   └── ProductsController.cs
├── Models/
│   └── Product.cs
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
└── MiddlewareLearning.csproj
```

## 4. Create and run

Requirements: .NET 8 SDK.

```bash
dotnet restore
dotnet run
```

Open the Swagger address printed in the terminal, or call the API endpoints below. The API key for this local learning demo is set in appsettings.json. Never store a real production secret in source control.

## 5. Test with Postman

First get the API URL printed by `dotnet run`.

| Request | Header | Expected |
|---|---|---|
| GET /api/products | no key | 401 |
| GET /api/products | X-API-Key: local-learning-key | 200 |
| GET /api/products/error | X-API-Key: local-learning-key | 500 with safe message |
| GET /api/products | valid key | Response includes X-App-Name header |

Swagger paths are allowed without the demo API key.

## 6. Middleware order

This sample uses this order:

1. Global exception middleware — catches errors from components later in the pipeline.
2. Request logging middleware — logs request start and response status/duration.
3. HTTPS redirection — redirects HTTP to HTTPS when HTTPS is configured.
4. Routing — identifies the endpoint.
5. API key middleware — protects /api endpoints in this teaching example.
6. Response header middleware — adds a response header after the endpoint completes.
7. MapControllers — runs the matching action.

For a real application, authentication and authorization middleware normally follow routing in the documented order. This demo's API-key check is custom teaching code, not a replacement for ASP.NET Core authentication.

## 7. Concepts in simple words

| Term | Simple explanation |
|---|---|
| Middleware | One checkpoint in the request pipeline |
| HttpContext | The current request and response |
| RequestDelegate | A reference to the next middleware |
| InvokeAsync | The method ASP.NET Core calls for each request |
| _next(context) | Pass request to the next checkpoint |
| Short-circuit | Stop pipeline and send response immediately |
| Use | Add middleware that can call next |
| Run | Add a terminal middleware; no next component |
| Map | Branch pipeline based on a path |
| Built-in middleware | Middleware provided by ASP.NET Core |
| Custom middleware | Middleware written by your application |

## 8. Use, Run and Map

- `app.Use(...)`: can run code before/after next.
- `app.Run(...)`: terminal; doesn't pass to another middleware.
- `app.Map("/admin", ...)`: branches the pipeline for matching path segments.

## 9. Middleware vs MVC filters

Middleware operates at the application HTTP pipeline level, before/after endpoint execution. MVC filters operate inside the MVC action invocation pipeline, around controller/action execution. Use middleware for broad concerns such as exception handling, request logging and headers. Use filters for action-specific concerns such as action validation or action result processing.

## 10. Production cautions

- Keep secrets out of appsettings.json and Git.
- Prefer built-in authentication/authorization over homemade API-key authentication for user identity.
- Don't expose exception details to clients in production.
- Be careful reading request bodies: buffering, size limits and streams matter.
- Middleware order affects security and behaviour.
- Use structured logs and correlation/trace IDs.
- Add tests for both successful and rejected requests.

## 11. Practice exercises

1. Add a middleware that logs the current UTC timestamp.
2. Add a response header called `X-Correlation-Id`.
3. Add middleware that allows only GET requests under `/api`.
4. Add a request timer and log elapsed milliseconds.
5. Change middleware order and observe the output.
6. Use `app.Map("/admin", ...)` to create a separate pipeline branch.

See `NOTES.md` for a longer beginner explanation.
