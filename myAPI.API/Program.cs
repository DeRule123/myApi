using myAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext services
builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddCors(options =>
{
    var origins = new List<string>();
    var blazorHttpUrl = builder.Configuration.GetConnectionString("blazorUIhttp");
    var blazorHttpsUrl = builder.Configuration.GetConnectionString("blazorUIhttps");

    if (builder.Environment.EnvironmentName == "Development")
    {
        origins.Add(!string.IsNullOrEmpty(blazorHttpUrl) ? blazorHttpUrl : "http://localhost:5149");
    }
    origins.Add(!string.IsNullOrEmpty(blazorHttpsUrl) ? blazorHttpsUrl : builder.Environment.EnvironmentName == "Development" ? "https://localhost:5149" : "https://localhost:5157");

    options.AddPolicy("AllowBlazorUI", policy =>
    {
        policy.WithOrigins(origins.ToArray())
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

// Add controllers
builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors();

CreateDbIfNoExist(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

void CreateDbIfNoExist(IServiceProvider services)
{
    if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataContext>();

        context.Database.Migrate();
    }
}

public partial class Program { }