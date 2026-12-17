using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HospitalQuirofanos.API.Domain.Entities;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;

namespace HospitalQuirofanos.API.Controllers;

[ApiController]
[Route("api/auth")]
[Authorize]
public sealed class AuthController(HospitalQuirofanosDbContext db, IPasswordHasher<Usuario> hasher) : ControllerBase
{
    private static readonly SemaphoreSlim LoginLock = new(1, 1);
    public sealed record LoginRequest([Required, StringLength(100)] string Cuenta,
        [Required, StringLength(200)] string Password, bool Recordarme = false);
    public sealed record PasswordRequest([Required, StringLength(200)] string Actual,
        [Required, StringLength(200, MinimumLength = 12)] string Nueva);
    private static object Perfil(Usuario u) => new { u.Id, u.Cuenta, u.Nombre, u.Rol };

    [HttpPost("login"), AllowAnonymous, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequest solicitud)
    {
        await LoginLock.WaitAsync();
        try
        {
            var cuenta = solicitud.Cuenta.Trim().ToLowerInvariant();
            var usuario = await db.Usuarios.SingleOrDefaultAsync(x => x.Cuenta == cuenta);
            var dummy = new Usuario();
            var hash = usuario?.PasswordHash ?? hasher.HashPassword(dummy, "cuenta-inexistente");
            var resultado = hasher.VerifyHashedPassword(usuario ?? dummy, hash, solicitud.Password);
            if (usuario is null || !usuario.Activo || usuario.BloqueadoHastaUtc > DateTime.UtcNow ||
                resultado == PasswordVerificationResult.Failed)
            {
                if (usuario is not null && usuario.BloqueadoHastaUtc <= DateTime.UtcNow)
                { usuario.IntentosFallidos = 0; usuario.BloqueadoHastaUtc = null; }
                if (usuario is not null && !(usuario.BloqueadoHastaUtc > DateTime.UtcNow))
                {
                    usuario.IntentosFallidos++;
                    if (usuario.IntentosFallidos >= 5) usuario.BloqueadoHastaUtc = DateTime.UtcNow.AddMinutes(15);
                    await db.SaveChangesAsync();
                }
                return Unauthorized(new { mensaje = "Credenciales incorrectas o cuenta temporalmente bloqueada." });
            }
            usuario.IntentosFallidos = 0;
            usuario.BloqueadoHastaUtc = null;
            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
                usuario.PasswordHash = hasher.HashPassword(usuario, solicitud.Password);
            await db.SaveChangesAsync();
            await IniciarSesion(usuario, solicitud.Recordarme);
            return Ok(Perfil(usuario));
        }
        finally { LoginLock.Release(); }
    }

    private Task IniciarSesion(Usuario usuario, bool persistente) => HttpContext.SignInAsync(
        new ClaimsPrincipal(new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Role, usuario.Rol),
            new Claim("version", usuario.VersionSesion)
        }, "Cookies")), new AuthenticationProperties { IsPersistent = persistente,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8), AllowRefresh = false });

    [HttpGet("sesion")]
    public async Task<IActionResult> Sesion() => Ok(Perfil(await db.Usuarios.SingleAsync(
        x => x.Id == long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!))));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return NoContent(); }

    [HttpPost("password")]
    public async Task<IActionResult> Password(PasswordRequest solicitud)
    {
        var usuario = await db.Usuarios.SingleAsync(x => x.Id == long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        if (hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, solicitud.Actual) == PasswordVerificationResult.Failed)
            return BadRequest(new { mensaje = "La contraseña actual no es correcta." });
        if (solicitud.Actual == solicitud.Nueva) return BadRequest(new { mensaje = "Usa una contraseña diferente." });
        usuario.PasswordHash = hasher.HashPassword(usuario, solicitud.Nueva);
        usuario.VersionSesion = Guid.NewGuid().ToString();
        await db.SaveChangesAsync();
        await IniciarSesion(usuario, false);
        return NoContent();
    }
}
