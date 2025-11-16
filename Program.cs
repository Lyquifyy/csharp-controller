var builder = WebApplication.CreateBuilder(args);

// Register controller services
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();

// Enable routing and map controllers
app.UseRouting();
app.UseCors("AllowReactApp");
app.MapControllers();

app.Run();