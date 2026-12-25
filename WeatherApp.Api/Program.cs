using WeatherApp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<DateParser>();
builder.Services.AddSingleton<WeatherStorage>();
builder.Services.AddSingleton<WeatherService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("UiPolicy", policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("UiPolicy");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
