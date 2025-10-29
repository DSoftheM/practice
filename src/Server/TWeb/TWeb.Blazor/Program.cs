using Microsoft.EntityFrameworkCore;
using TWeb.Blazor.Components;
using TWeb.Blazor.Components.Pages.Auth;
using TWeb.Blazor.Startup;
using TWeb.Services.Auth;
using TWeb.Storage;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

// Add services to the container.
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddBlazorBootstrap();
builder.Services.AddHttpContextAccessor();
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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();