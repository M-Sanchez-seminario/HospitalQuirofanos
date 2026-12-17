using System.ComponentModel.DataAnnotations;
using HospitalQuirofanos.API.Domain.Entities;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace HospitalQuirofanos.API.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "Administrador")]
public sealed class UsuariosController(HospitalQuirofanosDbContext db, IPasswordHasher<Usuario> hasher) : ControllerBase
{
    public sealed record CrearUsuarioRequest(
        [Required, StringLength(160)] string Nombre,
        [Required, StringLength(100, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9._@-]+$", ErrorMessage = "El usuario solo admite letras, números, puntos, guiones, guion bajo y @.")] string Cuenta,
        [Required, RegularExpression("^(Administrador|Registro)$", ErrorMessage = "Selecciona un rol válido.")] string Rol,
        [Required, StringLength(200, MinimumLength = 12)] string Password);

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var usuarios = await db.Usuarios.AsNoTracking().OrderBy(x => x.Nombre).ThenBy(x => x.Cuenta)
            .Select(x => new { x.Id, x.Nombre, x.Cuenta, x.Rol, x.Activo })
            .ToListAsync(cancellationToken);
        return Ok(usuarios);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearUsuarioRequest solicitud, CancellationToken cancellationToken)
    {
        var nombre = solicitud.Nombre.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest(new { mensaje = "Ingresa el nombre de la persona." });
        if (string.IsNullOrWhiteSpace(solicitud.Password))
            return BadRequest(new { mensaje = "La contraseña no puede contener solo espacios." });

        var cuenta = solicitud.Cuenta.ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(x => x.Cuenta == cuenta, cancellationToken))
            return Conflict(new { mensaje = "Ese nombre de usuario ya está registrado." });

        var usuario = new Usuario { Nombre = nombre, Cuenta = cuenta, Rol = solicitud.Rol };
        usuario.PasswordHash = hasher.HashPassword(usuario, solicitud.Password);
        db.Usuarios.Add(usuario);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Conflict(new { mensaje = "Ese nombre de usuario ya está registrado." });
        }

        return CreatedAtAction(nameof(Listar), new { usuario.Id, usuario.Nombre, usuario.Cuenta, usuario.Rol, usuario.Activo });
    }
}
