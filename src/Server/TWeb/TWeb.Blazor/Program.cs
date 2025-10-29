using Microsoft.EntityFrameworkCore;
using TWeb.Blazor.Components;
using TWeb.Blazor.Components.Pages.Auth;
using TWeb.Blazor.Startup;
using TWeb.Services.Auth;
using TWeb.Storage;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
var jwtSecret = builder.Configuration.GetJwtSecretOrThrow();

// Add services to the container.
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddBlazorBootstrap();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAppAuthentication(jwtSecret);
builder.Services.AddHttpClient<SignUp>(client =>
{
    // client.BaseAddress = new Uri("http://localhost:5138");
});

builder.Services.AddControllers();
builder.Services.AddScoped<TokenGeneratorService>();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<AuthService>();

builder.Services.AddOptionsWithValidation<AuthConfiguration, AuthConfigurationValidator>("Auth");

var app = builder.Build();

await DbStartup.Run(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapControllers().RequireAuthorization();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .RequireAuthorization();

app.Run();