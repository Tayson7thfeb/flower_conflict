var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/", () =>
{
    return "Flower Shop API - Developer A";
});

app.Run();