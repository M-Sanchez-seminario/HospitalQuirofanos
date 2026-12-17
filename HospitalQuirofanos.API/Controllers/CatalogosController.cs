using Microsoft.AspNetCore.Authorization;
using HospitalQuirofanos.API.Contracts.Catalogos;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalQuirofanos.API.Controllers;

[ApiController]
public sealed class CatalogosController(
    HospitalQuirofanosDbContext context) : ControllerBase
{
    [HttpGet("/api/especialidades")]
    public async Task<ActionResult<IReadOnlyList<EspecialidadDto>>>
        ObtenerEspecialidades(
            CancellationToken cancellationToken)
    {
        var resultado = await context.Especialidades
            .AsNoTracking()
            .Where(x => x.Activa)
            .OrderBy(x => x.Nombre)
            .Select(x => new EspecialidadDto(
                x.Id,
                x.Nombre,
                x.Activa))
            .ToListAsync(cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("/api/quirofanos")]
    public async Task<ActionResult<IReadOnlyList<QuirofanoDto>>>
        ObtenerQuirofanos(
            [FromQuery] bool soloHabilitados = false,
            CancellationToken cancellationToken = default)
    {
        var consulta = context.Quirofanos
            .AsNoTracking()
            .AsQueryable();

        if (soloHabilitados)
        {
            consulta = consulta.Where(x => x.Habilitado);
        }

        var resultado = await consulta
            .OrderBy(x => x.Nombre)
            .Select(x => new QuirofanoDto(
                x.Id,
                x.Nombre,
                x.Sector,
                x.Habilitado,
                x.MotivoInhabilitacion))
            .ToListAsync(cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("/api/medicos")]
    public async Task<ActionResult<IReadOnlyList<MedicoDto>>>
        ObtenerMedicos(
            [FromQuery] bool soloActivos = true,
            CancellationToken cancellationToken = default)
    {
        var consulta = context.Medicos
            .AsNoTracking()
            .AsQueryable();

        if (soloActivos)
        {
            consulta = consulta.Where(x => x.Activo);
        }

        var resultado = await consulta
            .OrderBy(x => x.Apellidos)
            .ThenBy(x => x.Nombres)
            .Select(x => new MedicoDto(
                x.Id,
                x.Nombres,
                x.Apellidos,
                $"{x.Nombres} {x.Apellidos}",
                x.EspecialidadId,
                x.Especialidad.Nombre,
                x.Activo))
            .ToListAsync(cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("/api/pacientes"), Authorize(Roles = "Administrador")]
    public async Task<ActionResult<IReadOnlyList<PacienteDto>>>
        ObtenerPacientes(
            [FromQuery] string? buscar = null,
            CancellationToken cancellationToken = default)
    {
        var consulta = context.Pacientes
            .AsNoTracking()
            .Where(x => x.Activo);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";

            consulta = consulta.Where(x =>
                EF.Functions.ILike(
                    x.NumeroHistoriaClinica,
                    patron) ||
                EF.Functions.ILike(
                    x.Nombres,
                    patron) ||
                EF.Functions.ILike(
                    x.Apellidos,
                    patron));
        }

        var resultado = await consulta
            .OrderBy(x => x.Apellidos)
            .ThenBy(x => x.Nombres)
            .Take(100)
            .Select(x => new PacienteDto(
                x.Id,
                x.NumeroHistoriaClinica,
                x.Nombres,
                x.Apellidos,
                $"{x.Nombres} {x.Apellidos}",
                x.DocumentoIdentidad,
                x.FechaNacimiento,
                x.Activo))
            .ToListAsync(cancellationToken);

        return Ok(resultado);
    }
}
