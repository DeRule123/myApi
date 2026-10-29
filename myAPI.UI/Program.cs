using Microsoft.VisualBasic;
using myAPI.UI.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HttpClient with the base url
builder.Services.AddHttpClient("RoutinesAPIClient", client =>
{
    var environment = builder.Environment.EnvironmentName;
    var protocol = builder.Configuration["API_PROTOCOL"] ?? "https";

    var apiBaseUrl = environment switch
    {
        "Development" => protocol == "http" ? builder.Configuration.GetConnectionString("API_http") : builder.Configuration.GetConnectionString("API_https"),
        _ => builder.Configuration.GetConnectionString("API_https")
    };
    client.BaseAddress = new Uri(apiBaseUrl ?? "http://localhost:5001");

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
