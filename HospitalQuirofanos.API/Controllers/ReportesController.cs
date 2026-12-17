using System.Text.Json;
using HospitalQuirofanos.API.Contracts.Cirugias;
using HospitalQuirofanos.API.Domain.Entities;
using HospitalQuirofanos.API.Domain.Enums;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace HospitalQuirofanos.API.Controllers;

[ApiController]
[Route("api/reportes/cirugias")]
[Authorize(Roles = "Administrador")]
public sealed class ReportesController(HospitalQuirofanosDbContext db) : ControllerBase
{
    private sealed record Cursor(DateOnly Fecha, TimeOnly HoraInicio, long Id);

    [HttpGet]
    public async Task<ActionResult<PaginaReporteDto>> Obtener(
        [FromQuery] FiltrosReporte filtros, CancellationToken cancellationToken)
    {
        if (filtros.FechaDesde is null || filtros.FechaHasta is null || filtros.FechaDesde > filtros.FechaHasta)
            return BadRequest(new { mensaje = "Selecciona un período válido para el reporte." });
        if (filtros.FechaReferencia is null || filtros.HoraReferencia is null)
            return BadRequest(new { mensaje = "Indica la fecha y hora de referencia del reporte." });
        if (filtros.Limite is < 1 or > 200 || filtros.Buscar?.Length > 200 ||
            filtros.Estado.HasValue && !Enum.IsDefined(filtros.Estado.Value))
            return BadRequest(new { mensaje = "Los filtros o el tamaño de página no son válidos." });

        Cursor? cursor = null;
        if (!string.IsNullOrEmpty(filtros.Despues))
        {
            try
            {
                if (filtros.Despues.Length > 256) throw new FormatException();
                cursor = JsonSerializer.Deserialize<Cursor>(WebEncoders.Base64UrlDecode(filtros.Despues));
                if (cursor is null || cursor.Id <= 0) throw new FormatException();
            }
            catch (Exception ex) when (ex is FormatException or JsonException or ArgumentException)
            {
                return BadRequest(new { mensaje = "La página solicitada no es válida. Actualiza el reporte." });
            }
        }

        var fechaReferencia = filtros.FechaReferencia.Value;
        var horaReferencia = filtros.HoraReferencia.Value;
        var cirugias = db.Cirugias.AsNoTracking()
            .Where(c => c.Fecha >= filtros.FechaDesde.Value && c.Fecha <= filtros.FechaHasta.Value);
        if (filtros.QuirofanoId.HasValue)
            cirugias = cirugias.Where(c => c.QuirofanoId == filtros.QuirofanoId.Value);

        if (!string.IsNullOrWhiteSpace(filtros.Buscar))
        {
            var patron = "%" + filtros.Buscar.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            cirugias = cirugias.Where(c => EF.Functions.ILike(
                c.PacienteNombre + " " +
                (c.TipoPaciente == TipoPaciente.Sus ? "SUS" : c.TipoPaciente == TipoPaciente.Particular ? "Particular" : "No registrado") + " " +
                (c.Diagnostico ?? "") + " " + c.Procedimiento + " " +
                (c.TipoCirugia == TipoCirugia.Planificada ? "Planificada" : c.TipoCirugia == TipoCirugia.Emergencia ? "Emergencia" : "No registrado") + " " +
                (c.Cirujano != null ? c.Cirujano.Especialidad.Nombre : c.QuirofanoId == 5 ? "Oftalmología" : "No especificada") + " " +
                c.CirujanoNombre + " " + (c.Instrumentista ?? "") + " " + (c.AnestesiologoNombre ?? "") + " " +
                (c.Circulante ?? "") + " " + (c.ContenedorInstrumental ?? "") + " " + (c.Observaciones ?? "") + " " + c.Quirofano.Nombre,
                patron, "\\"));
        }

        var consulta = cirugias.Select(c => new
        {
            Cirugia = c,
            EstadoVisible = c.Estado == EstadoCirugia.Cancelada || c.Estado == EstadoCirugia.Reprogramada || c.Estado == EstadoCirugia.Finalizada
                ? c.Estado
                : c.Fecha < fechaReferencia || c.Fecha == fechaReferencia && c.HoraFin <= horaReferencia
                    ? EstadoCirugia.Finalizada
                    : c.Fecha == fechaReferencia && c.HoraInicio <= horaReferencia
                        ? EstadoCirugia.EnCirugia
                        : c.Fecha == fechaReferencia && c.HoraInicio.AddMinutes(-30) <= horaReferencia
                            ? EstadoCirugia.Preparacion : EstadoCirugia.Programada
        });
        if (filtros.Estado.HasValue)
            consulta = consulta.Where(x => x.EstadoVisible == filtros.Estado.Value);

        ResumenReporteDto? resumen = null;
        if (filtros.IncluirResumen)
        {
            resumen = await consulta.GroupBy(_ => 1).Select(g => new ResumenReporteDto(
                g.LongCount(),
                g.LongCount(x => x.EstadoVisible == EstadoCirugia.Finalizada),
                g.LongCount(x => x.EstadoVisible == EstadoCirugia.Reprogramada),
                g.Sum(x => x.Cirugia.Estado == EstadoCirugia.Cancelada ? 0L :
                    (long)(x.Cirugia.HoraFin.Hour * 60 + x.Cirugia.HoraFin.Minute -
                        x.Cirugia.HoraInicio.Hour * 60 - x.Cirugia.HoraInicio.Minute))))
                .SingleOrDefaultAsync(cancellationToken) ?? new ResumenReporteDto(0, 0, 0, 0);
        }

        var pagina = consulta.Select(x => x.Cirugia);
        if (cursor is not null)
        {
            var fecha = cursor.Fecha;
            var hora = cursor.HoraInicio;
            var id = cursor.Id;
            pagina = pagina.Where(c => EF.Functions.GreaterThan(
                ValueTuple.Create(c.Fecha, c.HoraInicio, c.Id), ValueTuple.Create(fecha, hora, id)));
        }
        var registros = await CirugiasController.Proyectar(pagina
                .OrderBy(c => c.Fecha).ThenBy(c => c.HoraInicio).ThenBy(c => c.Id)
                .Take(filtros.Limite + 1))
            .ToListAsync(cancellationToken);
        string? siguiente = null;
        if (registros.Count > filtros.Limite)
        {
            registros.RemoveAt(registros.Count - 1);
            var ultimo = registros[^1];
            siguiente = WebEncoders.Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new Cursor(ultimo.Fecha, ultimo.HoraInicio, ultimo.Id)));
        }
        return Ok(new PaginaReporteDto(registros, resumen, siguiente));
    }
}
