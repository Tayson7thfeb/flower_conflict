var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
app.Run();