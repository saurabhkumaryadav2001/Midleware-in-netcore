# Middleware Notes — Simple English

## Imagine a restaurant

You enter a restaurant:
1. The receptionist welcomes you.
2. A staff member checks your booking.
3. The waiter takes your order.
4. The kitchen prepares food.
5. The waiter brings the response to you.

An API is similar. A request travels through checkpoints before it reaches its controller. Those checkpoints are middleware.

## What actually happens?

Suppose Postman calls:

`GET /api/products`

The request enters ASP.NET Core. Middleware can inspect it, add information, check access, or stop it. If allowed, it reaches the controller. The response then travels back through middleware.

### HttpContext

Think of HttpContext as a folder containing all information about this one visitor/request:
- Request: URL, method, headers, query string, body.
- Response: status code, headers, response body.
- User: authenticated user information (when authentication is configured).
- TraceIdentifier: a request identifier useful for troubleshooting.

### RequestDelegate

`RequestDelegate` represents the next step in the pipeline. In custom middleware, we usually store it in a field called `_next`.

### InvokeAsync

ASP.NET Core calls `InvokeAsync(HttpContext context)` for each request handled by that middleware.

### The golden line: await _next(context)

Before that line: do something before the next middleware.
At that line: pass the request onward.
After that line: the next middleware/endpoint has finished and the response is coming back.

If you do not call it, later middleware and the controller will not run. This is useful for rejecting an invalid API key and returning 401.

## Custom middleware anatomy

```csharp
public class MyMiddleware
{
    private readonly RequestDelegate _next;

    public MyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Before the next middleware
        await _next(context);
        // After the next middleware
    }
}
```

- Constructor receives the next component.
- InvokeAsync runs per request.
- HttpContext is the current request context.
- _next continues the pipeline.

## Order matters

If exception middleware is registered early, it can catch errors from middleware and endpoints registered after it. If it is registered too late, earlier middleware errors may escape it.

If API-key middleware returns 401 before calling next, the controller is never executed.

## app.Use, app.Run, app.Map

`Use` — a middleware component can call the next component.
`Run` — terminal middleware; it ends the pipeline.
`Map` — creates a branch for a matching path.

## Common built-in middleware
- UseHttpsRedirection: redirects HTTP to HTTPS when configured.
- UseRouting: matches the URL to an endpoint.
- UseCors: applies cross-origin rules.
- UseAuthentication: attempts to identify the user.
- UseAuthorization: checks access rules.
- UseResponseCompression: compresses eligible responses.
- UseExceptionHandler: handles unhandled exceptions in the configured pipeline.

Authentication identifies *who you are*. Authorization checks *what you are allowed to do*.

## Common interview answers

**Q: What is middleware?**  
A: Middleware is a component in the ASP.NET Core HTTP pipeline. It can inspect a request, call the next component, inspect the response, or stop the pipeline.

**Q: What is RequestDelegate?**  
A: It represents the next middleware component.

**Q: What happens if next is not called?**  
A: The pipeline stops at that middleware. The controller and later components do not execute.

**Q: Why does order matter?**  
A: Each component sees the request at a different stage. For example, exception handling should be early, and authorization needs authentication to have run first.

**Q: Middleware vs filters?**  
A: Middleware wraps the application request pipeline. MVC filters run inside MVC around controller/action execution.

**Q: Use vs Run?**  
A: Use can call next; Run is terminal and ends that branch of the pipeline.

## Debugging exercises
1. Put a breakpoint before and after `await _next(context)`.
2. Call the endpoint and notice the order.
3. Remove the `_next` call from ApiKeyMiddleware and see why controller does not execute.
4. Call the error endpoint and observe exception middleware.
5. Remove the API key and observe the short-circuit 401.

## Production reminders
Use ASP.NET Core authentication, authorization, rate limiting and secure secrets where appropriate. Do not expose stack traces or internal exception messages to users. Avoid logging passwords, tokens, API keys or sensitive request bodies.
