using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TWeb.Blazor;
using TWeb.Blazor.Components;
using TWeb.Blazor.Components.Pages.Auth;
using TWeb.Blazor.Extensions;
using TWeb.Blazor.Startup;
using TWeb.Services;
using TWeb.Services.Auth;
using TWeb.Storage;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
var jwtSecret = builder.Configuration.GetJwtSecretOrThrow();

Console.WriteLine(123);
Console.WriteLine(connectionString);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowExtension",
        corsBuilder => corsBuilder
            // Todo: Get extension id from config/
            .WithOrigins("chrome-extension://agfhmflkflfaleejoaodcoeejjfbbglh", "https://web.telegram.org") 
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

// Add services to the container.
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddBlazorBootstrap();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAppAuthentication(jwtSecret);
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpClient<AuthHttpService>(client => { client.BaseAddress = new Uri("http://localhost:5138/"); });

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddTransient<PasswordValidator>();
builder.Services.AddScoped<DownloadsCounterService>();
builder.Services.AddScoped<DownloadsService>();
builder.Services.AddScoped<TokenGeneratorService>();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<UserService>();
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
app.UseExceptionHandler();
app.UseCors("AllowExtension");
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
// app.UseAntiforgery();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();