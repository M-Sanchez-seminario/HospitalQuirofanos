using Microsoft.AspNetCore.Mvc;

namespace HospitalQuirofanos.API.Controllers;

[ApiController]
[Route("api/estado-sistema")]
public class EstadoSistemaController : ControllerBase
{
    [HttpGet]
    public IActionResult ObtenerEstado()
    {
        return Ok(new
        {
            sistema = "HospitalQuirofanos",
            estado = "Disponible",
            fechaHoraUtc = DateTimeOffset.UtcNow
        });
    }
}