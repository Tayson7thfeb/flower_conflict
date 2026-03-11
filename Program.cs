var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");


var app = builder.Build();
app.MapGet("/api/flowers", () =>
{
    var flowers = new[]
    {
        new { Id = 1, Name = "Hoa hồng" },
        new { Id = 2, Name = "Hoa lan" },
        new { Id = 3, Name = "Hoa tulip" },
        new { Id = 4, Name = "Hoa cúc" }
    };

    return flowers;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin();
            policy.AllowAnyHeader();
            policy.AllowAnyMethod();
        });
});
app.UseStaticFiles();
app.UseRouting();

app.Run();

