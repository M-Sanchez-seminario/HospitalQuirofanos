using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalQuirofanos.API.Controllers;

[ApiController]
[Route("api/personal-sugerido")]
[Authorize(Roles = "Administrador,Registro")]
public sealed class PersonalSugeridoController(HospitalQuirofanosDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string campo, CancellationToken cancellationToken)
    {
        if (campo is not ("cirujano" or "anestesiologo" or "instrumentista" or "circulante"))
            return BadRequest(new { mensaje = "Selecciona un campo de personal válido." });

        var nombres = await db.NombresPersonal.AsNoTracking()
            .Where(x => x.Campo == campo && x.Usos >= 5)
            .OrderByDescending(x => x.Usos).ThenBy(x => x.Nombre)
            .Select(x => new { x.Nombre }).ToListAsync(cancellationToken);
        return Ok(nombres);
    }
}
