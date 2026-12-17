using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using System.Security.Cryptography.X509Certificates;
using System.Threading.RateLimiting;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Application.Services;
using ProyectoFinalCsBasico.Components;
using ProyectoFinalCsBasico.Domain.Repositories;
using ProyectoFinalCsBasico.Infrastructure.Persistence;
using ProyectoFinalCsBasico.Infrastructure.Repositories;
using ProyectoFinalCsBasico.Web.Security;

var builder = WebApplication.CreateBuilder(args);

var configuredPassword = builder.Configuration["Authentication:Password"];
if (string.IsNullOrWhiteSpace(configuredPassword) || configuredPassword.Length < 12)
    throw new InvalidOperationException("Configura Authentication:Password con al menos 12 caracteres antes de iniciar la aplicación.");

var passwordHasher = new PasswordHasher<string>();
var sharedPasswordHash = passwordHasher.HashPassword("PuntoVenta", configuredPassword);
builder.Services.AddSingleton<IPasswordHasher<string>>(passwordHasher);
builder.Services.AddSingleton(new SharedPasswordCredential(sharedPasswordHash));
var configuredCookieSecurity = builder.Configuration["Authentication:CookieSecurePolicy"];
var cookieSecurePolicy = Enum.TryParse<CookieSecurePolicy>(configuredCookieSecurity, ignoreCase: true, out var parsedCookieSecurity)
    ? parsedCookieSecurity
    : builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;

var dataProtectionKeyPath = builder.Configuration["DataProtection:KeyPath"];
if (!string.IsNullOrWhiteSpace(dataProtectionKeyPath))
{
    Directory.CreateDirectory(dataProtectionKeyPath);
    var dataProtection = builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeyPath))
        .SetApplicationName("ProyectoFinalCsBasico");

    var certificatePath = builder.Configuration["DataProtection:CertificatePath"];
    if (!string.IsNullOrWhiteSpace(certificatePath))
    {
        if (!File.Exists(certificatePath))
            throw new InvalidOperationException("No se encontró el certificado configurado para proteger las claves de sesión.");

        var certificate = X509CertificateLoader.LoadPkcs12FromFile(
            certificatePath,
            builder.Configuration["DataProtection:CertificatePassword"],
            X509KeyStorageFlags.EphemeralKeySet);
        builder.Services.AddSingleton(certificate);
        dataProtection.ProtectKeysWithCertificate(certificate);
    }
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AuthorizeFilter()));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "PuntoVenta.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(5),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IVentaService, VentaService>();
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();
builder.Services.AddScoped<IFacturaService, FacturaService>();
builder.Services.AddSingleton<BusinessClock>();

var app = builder.Build();

// Compose activa esta opción y aplica las migraciones cuando SQL Server está listo.
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        await db.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    if (app.Configuration.GetValue("Web:EnableHttpsRedirection", true))
        app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "catalogos",
    pattern: "catalogos/{controller=Categorias}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Ventas}/{action=Index}/{id?}");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();



