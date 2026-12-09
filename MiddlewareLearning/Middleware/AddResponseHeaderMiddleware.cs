namespace MiddlewareLearning.Middleware;

public sealed class AddResponseHeaderMiddleware
{
    private readonly RequestDelegate _next;

    public AddResponseHeaderMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-App-Name"] = "MiddlewareLearning";
            return Task.CompletedTask;
        });

        await _next(context);
    }
}