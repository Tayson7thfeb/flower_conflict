var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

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

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseCors("AllowAll");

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

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync("{\"error\":\"Server error from A\"}");
    });
});

app.Run();