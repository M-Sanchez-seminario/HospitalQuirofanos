using HospitalQuirofanos.API.Domain.Entities;
using HospitalQuirofanos.API.Infrastructure.Seguridad;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Threading.RateLimiting;
using System.Text.Json.Serialization;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using HospitalQuirofanos.API.Infrastructure.Instalacion;
using Microsoft.Extensions.Hosting.WindowsServices;

if (args.Contains("--comprobar-publicacion", StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine("PUBLICACION_OK");
    return;
}
var inicializarBase = args.Contains("--inicializar-base", StringComparer.OrdinalIgnoreCase);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args.Where(argumento => !argumento.Equals("--inicializar-base", StringComparison.OrdinalIgnoreCase)).ToArray(),
    ContentRootPath = WindowsServiceHelpers.IsWindowsService() ? AppContext.BaseDirectory : null
});
builder.Host.UseWindowsService(options => options.ServiceName = "HospitalQuirofanos");
ConfiguracionServidor.CargarSecretos(builder.Configuration);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
if (OperatingSystem.IsWindows() && WindowsServiceHelpers.IsWindowsService())
    builder.Logging.AddEventLog(options =>
    {
        if (OperatingSystem.IsWindows()) options.SourceName = "HospitalQuirofanos";
    });

ConfiguracionServidor.ConfigurarClaves(builder.Services, builder.Configuration);
using var certificadoServidor = inicializarBase ? null : ConfiguracionServidor.ConfigurarHttps(builder.WebHost, builder.Configuration);

var connectionString =
    builder.Configuration.GetConnectionString(
        "HospitalQuirofanos");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró la conexión HospitalQuirofanos.");
}

builder.Services.AddDbContext<HospitalQuirofanosDbContext>(
    options =>
    {
        options.UseNpgsql(connectionString);
    });

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<ValidarSesion>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.Cookie.Name = "__Host-HospitalSesion";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = builder.Environment.IsDevelopment() ? SameSiteMode.None : SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = false;
        options.EventsType = typeof(ValidarSesion);
    });
builder.Services.AddAuthorization(options => {
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});
builder.Services.AddRateLimiter(options => {
    options.RejectionStatusCode = 429;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 15,
            Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "FrontendDevelopment",
        policy =>
        {
            policy
                .WithOrigins(
                    "http://localhost:5173",
                    "https://localhost:5173",
                    "http://127.0.0.1:5173",
                    "https://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

var app = builder.Build();

if (inicializarBase)
{
    await using var scope = app.Services.CreateAsyncScope();
    var contexto = scope.ServiceProvider.GetRequiredService<HospitalQuirofanosDbContext>();
    await contexto.Database.MigrateAsync();
    await UsuariosIniciales.CrearAsync(contexto, builder.Configuration, app.Environment,
        scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>());
    Console.WriteLine("Base preparada. Los datos existentes se conservan.");
    return;
}

if (app.Environment.IsDevelopment())
{
    await using var scope =
        app.Services.CreateAsyncScope();

    var context = scope.ServiceProvider
        .GetRequiredService<
            HospitalQuirofanosDbContext>();

    await context.Database.MigrateAsync();
#if DEBUG
    await DevelopmentDataSeeder.SeedAsync(context);
#endif


    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseCors("FrontendDevelopment");
}
else
{
    app.UseExceptionHandler();
    app.UseHsts();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    await UsuariosIniciales.CrearAsync(
        scope.ServiceProvider.GetRequiredService<HospitalQuirofanosDbContext>(),
        builder.Configuration, app.Environment,
        scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>());
}
app.UseHttpsRedirection();

app.Use(async (context, next) => {
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    if (context.Request.Path.StartsWithSegments("/api") &&
        !HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method) &&
        !HttpMethods.IsOptions(context.Request.Method) &&
        context.Request.Headers["X-Hospital-Request"] != "1")
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsJsonAsync(new { mensaje = "Solicitud no válida." });
        return;
    }
    await next();
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/salud", () => Results.Ok(new { estado = "Disponible" })).AllowAnonymous();
app.MapFallback("/api/{**ruta}", () => Results.NotFound(new { mensaje = "El recurso solicitado no existe." }));
if (File.Exists(Path.Combine(app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot"), "index.html")))
    app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();
