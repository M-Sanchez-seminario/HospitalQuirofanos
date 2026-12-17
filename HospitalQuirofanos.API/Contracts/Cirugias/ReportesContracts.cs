using HospitalQuirofanos.API.Domain.Enums;

namespace HospitalQuirofanos.API.Contracts.Cirugias;

public sealed class FiltrosReporte
{
    public DateOnly? FechaDesde { get; set; }
    public DateOnly? FechaHasta { get; set; }
    public DateOnly? FechaReferencia { get; set; }
    public TimeOnly? HoraReferencia { get; set; }
    public EstadoCirugia? Estado { get; set; }
    public int? QuirofanoId { get; set; }
    public string? Buscar { get; set; }
    public string? Despues { get; set; }
    public int Limite { get; set; } = 50;
    public bool IncluirResumen { get; set; } = true;
}

public sealed record ResumenReporteDto(
    long Total, long Finalizadas, long Reprogramadas, long MinutosProgramados);

public sealed record PaginaReporteDto(
    IReadOnlyList<CirugiaDto> Registros, ResumenReporteDto? Resumen, string? Siguiente);
