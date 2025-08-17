using chat_api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Для локальной разработки. В продакшене укажите конкретный origin, например, "http://your-angular-app.com"
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Требуется для SignalR
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors("AllowAll");
app.MapHub<ChatHub>("/chatHub");

app.Run();
