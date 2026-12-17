using Microsoft.AspNetCore.Authorization;
using HospitalQuirofanos.API.Contracts.Cirugias;
using HospitalQuirofanos.API.Domain.Entities;
using HospitalQuirofanos.API.Domain.Enums;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalQuirofanos.API.Controllers;

[ApiController]
[Route("api/cirugias")]
public sealed class CirugiasController(
    HospitalQuirofanosDbContext context) : ControllerBase
{
    [HttpGet, Authorize(Roles = "Administrador")]
    public async Task<ActionResult<IReadOnlyList<CirugiaDto>>> Listar(
        [FromQuery] DateOnly? fecha,
        [FromQuery] DateOnly? fechaDesde,
        [FromQuery] DateOnly? fechaHasta,
        [FromQuery] EstadoCirugia? estado,
        [FromQuery] int? quirofanoId,
        [FromQuery] string? paciente,
        CancellationToken cancellationToken)
    {
        if (!fecha.HasValue && (!fechaDesde.HasValue || !fechaHasta.HasValue))
            return BadRequest(new { mensaje = "Selecciona una fecha o un período completo para consultar las cirugías." });
        if (fechaDesde.HasValue && fechaHasta.HasValue && fechaDesde > fechaHasta)
            return BadRequest(new { mensaje = "La fecha inicial no puede ser posterior a la fecha final." });

        var consulta = context.Cirugias
            .AsNoTracking()
            .AsQueryable();

        if (fecha.HasValue)
            consulta = consulta.Where(x => x.Fecha == fecha.Value);

        if (fechaDesde.HasValue)
            consulta = consulta.Where(x => x.Fecha >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            consulta = consulta.Where(x => x.Fecha <= fechaHasta.Value);

        if (estado.HasValue)
            consulta = consulta.Where(x => x.Estado == estado.Value);

        if (quirofanoId.HasValue)
            consulta = consulta.Where(x => x.QuirofanoId == quirofanoId.Value);

        if (!string.IsNullOrWhiteSpace(paciente))
        {
            var patron = $"%{paciente.Trim()}%";
            consulta = consulta.Where(x =>
                EF.Functions.ILike(x.PacienteNombre, patron));
        }

        var resultado = await Proyectar(
                consulta
                    .OrderBy(x => x.Fecha)
                    .ThenBy(x => x.HoraInicio)
                    .ThenBy(x => x.Id))
            .ToListAsync(cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("{id:long}"), Authorize(Roles = "Administrador")]
    public async Task<ActionResult<CirugiaDto>> ObtenerPorId(
        long id,
        CancellationToken cancellationToken)
    {
        var resultado = await Proyectar(
                context.Cirugias.AsNoTracking().Where(x => x.Id == id))
            .SingleOrDefaultAsync(cancellationToken);

        return resultado is null ? NotFound() : Ok(resultado);
    }

    [HttpPost, Authorize(Roles = "Administrador,Registro")]
    public async Task<ActionResult<CirugiaDto>> Crear(
        GuardarCirugiaRequest solicitud,
        CancellationToken cancellationToken)
    {
        if (User.IsInRole("Registro") && solicitud.Estado != EstadoCirugia.Programada)
            return StatusCode(403, new { mensaje = "El registro solo permite crear cirugías programadas." });
        var error = await Validar(solicitud, null, cancellationToken);
        if (error is not null)
            return Conflict(new { mensaje = error });

        var cirugia = new Cirugia();
        Asignar(cirugia, solicitud);

        context.Cirugias.Add(cirugia);
        await context.SaveChangesAsync(cancellationToken);

        var resultado = await BuscarDto(cirugia.Id, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cirugia.Id }, resultado);
    }

    [HttpPut("{id:long}"), Authorize(Roles = "Administrador")]
    public async Task<ActionResult<CirugiaDto>> Actualizar(
        long id,
        GuardarCirugiaRequest solicitud,
        CancellationToken cancellationToken)
    {
        var cirugia = await context.Cirugias
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (cirugia is null)
            return NotFound();

        var error = await Validar(solicitud, id, cancellationToken);
        if (error is not null)
            return Conflict(new { mensaje = error });

        Asignar(cirugia, solicitud);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new
            {
                mensaje = "La cirugía fue modificada por otro usuario. Recarga la agenda e inténtalo nuevamente."
            });
        }

        return Ok(await BuscarDto(id, cancellationToken));
    }

    [HttpDelete("{id:long}"), Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Eliminar(
        long id,
        CancellationToken cancellationToken)
    {
        var cirugia = await context.Cirugias
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (cirugia is null)
            return NotFound();

        context.Cirugias.Remove(cirugia);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new
            {
                mensaje = "La cirugía ya fue modificada o eliminada por otro usuario."
            });
        }

        return NoContent();
    }

    private async Task<string?> Validar(
        GuardarCirugiaRequest solicitud,
        long? idActual,
        CancellationToken cancellationToken)
    {
        if (solicitud.HoraInicio < new TimeOnly(8, 0))
            return "Las cirugías solo pueden programarse desde las 08:00.";

        if (solicitud.HoraFin <= solicitud.HoraInicio)
            return "La hora de finalización debe ser posterior a la hora de inicio.";

        if (solicitud.HoraFin > new TimeOnly(19, 0))
            return "Las cirugías deben finalizar hasta las 19:00.";

        if (string.IsNullOrWhiteSpace(solicitud.Procedimiento))
            return "El procedimiento es obligatorio.";

        if (solicitud.Procedimiento.Trim().Length > 250)
            return "El procedimiento no puede superar 250 caracteres.";

        if (solicitud.EdadPaciente is null)
            return "La edad del paciente es obligatoria.";
        if (!Enum.IsDefined(solicitud.UnidadEdadPaciente))
            return "Selecciona una unidad de edad válida.";
        var maximoEdad = solicitud.UnidadEdadPaciente switch
        {
            UnidadEdadPaciente.Meses => 1560,
            UnidadEdadPaciente.Dias => 47482,
            _ => 130
        };
        if (solicitud.EdadPaciente < 0 || solicitud.EdadPaciente > maximoEdad)
            return "La edad no está dentro del rango permitido para la unidad seleccionada.";

        if (solicitud.TipoPaciente == TipoPaciente.SinEspecificar ||
            !Enum.IsDefined(solicitud.TipoPaciente))
            return "Selecciona un tipo de paciente válido.";

        if (solicitud.TipoCirugia == TipoCirugia.SinEspecificar ||
            !Enum.IsDefined(solicitud.TipoCirugia))
            return "Selecciona un tipo de cirugía válido.";

        if (string.IsNullOrWhiteSpace(solicitud.Paciente))
            return "El nombre del paciente es obligatorio.";

        if (solicitud.Paciente.Trim().Length > 240)
            return "El nombre del paciente no puede superar 240 caracteres.";

        if (string.IsNullOrWhiteSpace(solicitud.Diagnostico))
            return "El diagnóstico es obligatorio.";

        if (solicitud.Diagnostico.Trim().Length > 500)
            return "El diagnóstico no puede superar 500 caracteres.";

        if (string.IsNullOrWhiteSpace(solicitud.Cirujano))
            return "El cirujano responsable es obligatorio.";

        if (solicitud.Cirujano.Trim().Length > 240)
            return "El nombre del cirujano no puede superar 240 caracteres.";

        if (solicitud.Anestesiologo?.Trim().Length > 240)
            return "El nombre del anestesiólogo no puede superar 240 caracteres.";

        if (solicitud.Instrumentista?.Trim().Length > 200)
            return "El instrumentista no puede superar 200 caracteres.";

        if (solicitud.Circulante?.Trim().Length > 200)
            return "El circulante no puede superar 200 caracteres.";

        if (solicitud.ContenedorInstrumental?.Trim().Length > 200)
            return "El contenedor instrumental no puede superar 200 caracteres.";

        if (solicitud.Observaciones?.Trim().Length > 1000)
            return "Las observaciones no pueden superar 1000 caracteres.";

        var quirofanoValido = await context.Quirofanos.AnyAsync(
            x => x.Id == solicitud.QuirofanoId && x.Habilitado,
            cancellationToken);
        if (!quirofanoValido)
            return "El quirófano seleccionado no existe o no está habilitado.";

        if (solicitud.Estado == EstadoCirugia.Cancelada)
            return null;

        var nombreCirujano = solicitud.Cirujano.Trim();
        var nombreAnestesiologo = string.IsNullOrWhiteSpace(solicitud.Anestesiologo)
            ? null
            : solicitud.Anestesiologo.Trim();

        var conflicto = await context.Cirugias
            .AsNoTracking()
            .Where(x => x.Fecha == solicitud.Fecha)
            .Where(x => x.Id != idActual)
            .Where(x => x.Estado != EstadoCirugia.Cancelada)
            .Where(x => x.HoraInicio < solicitud.HoraFin &&
                        solicitud.HoraInicio < x.HoraFin)
            .Where(x => x.QuirofanoId == solicitud.QuirofanoId ||
                        EF.Functions.ILike(x.CirujanoNombre, nombreCirujano) ||
                        nombreAnestesiologo != null &&
                        x.AnestesiologoNombre != null &&
                        EF.Functions.ILike(x.AnestesiologoNombre, nombreAnestesiologo))
            .Select(x => new
            {
                ConflictoSala = x.QuirofanoId == solicitud.QuirofanoId,
                ConflictoCirujano = EF.Functions.ILike(
                    x.CirujanoNombre,
                    nombreCirujano),
                x.HoraInicio,
                x.HoraFin,
                Quirofano = x.Quirofano.Nombre
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (conflicto is null)
            return null;

        if (conflicto.ConflictoSala)
            return $"El quirófano ya está ocupado de {conflicto.HoraInicio:HH\\:mm} a {conflicto.HoraFin:HH\\:mm}.";

        return conflicto.ConflictoCirujano
            ? $"El cirujano ya está asignado de {conflicto.HoraInicio:HH\\:mm} a {conflicto.HoraFin:HH\\:mm} en {conflicto.Quirofano}."
            : $"El anestesiólogo ya está asignado de {conflicto.HoraInicio:HH\\:mm} a {conflicto.HoraFin:HH\\:mm} en {conflicto.Quirofano}.";
    }

    private static void Asignar(Cirugia cirugia, GuardarCirugiaRequest solicitud)
    {
        cirugia.Fecha = solicitud.Fecha;
        cirugia.HoraInicio = solicitud.HoraInicio;
        cirugia.HoraFin = solicitud.HoraFin;
        cirugia.PacienteId = null;
        cirugia.PacienteNombre = solicitud.Paciente.Trim();
        cirugia.EdadPaciente = solicitud.EdadPaciente;
        cirugia.UnidadEdadPaciente = solicitud.UnidadEdadPaciente;
        cirugia.TipoPaciente = solicitud.TipoPaciente;
        cirugia.Diagnostico = solicitud.Diagnostico.Trim();
        cirugia.CirujanoId = null;
        cirugia.CirujanoNombre = solicitud.Cirujano.Trim();
        cirugia.Instrumentista = string.IsNullOrWhiteSpace(solicitud.Instrumentista)
            ? null
            : solicitud.Instrumentista.Trim();
        cirugia.AnestesiologoId = null;
        cirugia.AnestesiologoNombre = string.IsNullOrWhiteSpace(solicitud.Anestesiologo)
            ? null
            : solicitud.Anestesiologo.Trim();
        cirugia.Circulante = string.IsNullOrWhiteSpace(solicitud.Circulante)
            ? null
            : solicitud.Circulante.Trim();
        cirugia.ContenedorInstrumental = string.IsNullOrWhiteSpace(solicitud.ContenedorInstrumental)
            ? null
            : solicitud.ContenedorInstrumental.Trim();
        cirugia.QuirofanoId = solicitud.QuirofanoId;
        cirugia.Procedimiento = solicitud.Procedimiento.Trim();
        cirugia.TipoCirugia = solicitud.TipoCirugia;
        cirugia.Estado = solicitud.Estado;
        cirugia.Observaciones = string.IsNullOrWhiteSpace(solicitud.Observaciones)
            ? null
            : solicitud.Observaciones.Trim();
    }

    private async Task<CirugiaDto> BuscarDto(long id, CancellationToken cancellationToken) =>
        await Proyectar(context.Cirugias.AsNoTracking().Where(x => x.Id == id))
            .SingleAsync(cancellationToken);

    internal static IQueryable<CirugiaDto> Proyectar(IQueryable<Cirugia> consulta) =>
        consulta.Select(x => new CirugiaDto(
            x.Id,
            x.Fecha,
            x.HoraInicio,
            x.HoraFin,
            x.PacienteId,
            x.PacienteNombre,
            x.EdadPaciente,
            x.TipoPaciente,
            x.Diagnostico,
            x.CirujanoId,
            x.CirujanoNombre,
            x.Instrumentista,
            x.AnestesiologoId,
            x.AnestesiologoNombre,
            x.Circulante,
            x.ContenedorInstrumental,
            x.QuirofanoId,
            x.Quirofano.Nombre,
            x.Procedimiento,
            x.Cirujano != null
                ? x.Cirujano.Especialidad.Nombre
                : x.QuirofanoId == 5
                    ? "Oftalmología"
                    : "No especificada",
            x.TipoCirugia,
            x.Estado,
            x.Observaciones,
            x.FechaCreacionUtc,
            x.FechaActualizacionUtc,
            x.UnidadEdadPaciente));
}
