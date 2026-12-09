using MiddlewareLearning.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Order is important: this catches exceptions from later components.
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();

// Protect API routes but let Swagger and other paths load without the demo key.
app.UseMiddleware<ApiKeyMiddleware>();

// Adds a response header after the endpoint writes its response.
app.UseMiddleware<AddResponseHeaderMiddleware>();

app.MapControllers();
app.Run();
