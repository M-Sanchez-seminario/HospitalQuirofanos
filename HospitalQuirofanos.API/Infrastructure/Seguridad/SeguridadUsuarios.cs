using System.Security.Claims;
using HospitalQuirofanos.API.Domain.Entities;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HospitalQuirofanos.API.Infrastructure.Seguridad;

public sealed class ValidarSesion(HospitalQuirofanosDbContext db) : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var usuario = long.TryParse(id, out var numero)
            ? await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(x => x.Id == numero)
            : null;
        if (usuario is null || !usuario.Activo ||
            usuario.VersionSesion != context.Principal?.FindFirstValue("version") ||
            usuario.Rol != context.Principal?.FindFirstValue(ClaimTypes.Role))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
        }
    }
    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
    { context.Response.StatusCode = 401; return Task.CompletedTask; }
    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    { context.Response.StatusCode = 403; return Task.CompletedTask; }
}

public static class UsuariosIniciales
{
    public static async Task CrearAsync(HospitalQuirofanosDbContext db, IConfiguration config,
        IWebHostEnvironment entorno, IPasswordHasher<Usuario> hasher)
    {
        if (await db.Usuarios.AnyAsync()) return;
        var admin = config["UsuariosIniciales:AdminPassword"];
        var registro = config["UsuariosIniciales:RegistroPassword"];
        if (!entorno.IsDevelopment() && (string.IsNullOrWhiteSpace(admin) || string.IsNullOrWhiteSpace(registro)))
            throw new InvalidOperationException("Configura las contraseñas de UsuariosIniciales antes del primer inicio.");
        admin ??= Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)) + "a!";
        registro ??= Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)) + "a!";
        if (admin.Length < 12 || registro.Length < 12 || admin == registro)
            throw new InvalidOperationException("Las contraseñas iniciales deben ser distintas y tener al menos 12 caracteres.");
        var usuarios = new[] {
            new Usuario { Cuenta = "admin", Nombre = "Administración", Rol = "Administrador" },
            new Usuario { Cuenta = "registro", Nombre = "Registro quirúrgico", Rol = "Registro" }
        };
        usuarios[0].PasswordHash = hasher.HashPassword(usuarios[0], admin);
        usuarios[1].PasswordHash = hasher.HashPassword(usuarios[1], registro);
        db.Usuarios.AddRange(usuarios);
        await db.SaveChangesAsync();
        if (entorno.IsDevelopment())
            await File.WriteAllTextAsync(Path.Combine(entorno.ContentRootPath, "credenciales-iniciales.txt"),
                $"Acceso local inicial. Cambia las contraseñas desde tu sesión.\nadmin: {admin}\nregistro: {registro}\n");
    }
}
