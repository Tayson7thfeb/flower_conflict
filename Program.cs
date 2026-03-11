var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication("Bearer");
builder.Services.AddAuthorization();

app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
builder.WebHost.UseUrls("http://localhost:8080");

var app = builder.Build();

app.MapGet("/", () =>
{
    return "Flower Shop API - Developer B";
});
app.MapGet("/api/flowers", () =>
{
    var flowers = new[]
    {
        new { id = 1, name = "Rose", category = "Romantic" },
        new { id = 2, name = "Orchid", category = "Luxury" }
    };

    return flowers;
});
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsync("{\"title\":\"Server error from B\"}");
    });
});
app.Run();