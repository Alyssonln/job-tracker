using JobTracker.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();

app.MapControllers();

// Rotas desconhecidas da API respondem 404 (Problem Details), nunca o SPA.
app.MapFallback("/api/{**caminho}", () => Results.Problem(statusCode: StatusCodes.Status404NotFound));

// Demais rotas são do cliente (React Router) e caem no index.html do SPA.
app.MapFallbackToFile("index.html");

app.Run();
