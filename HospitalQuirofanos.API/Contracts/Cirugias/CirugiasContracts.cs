using HospitalQuirofanos.API.Domain.Enums;

namespace HospitalQuirofanos.API.Contracts.Cirugias;

public sealed record CirugiaDto(
    long Id,
    DateOnly Fecha,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    long? PacienteId,
    string Paciente,
    int? EdadPaciente,
    TipoPaciente TipoPaciente,
    string? Diagnostico,
    long? CirujanoId,
    string Cirujano,
    string? Instrumentista,
    long? AnestesiologoId,
    string? Anestesiologo,
    string? Circulante,
    string? ContenedorInstrumental,
    int QuirofanoId,
    string Quirofano,
    string Procedimiento,
    string Especialidad,
    TipoCirugia TipoCirugia,
    EstadoCirugia Estado,
    string? Observaciones,
    DateTime FechaCreacion,
    DateTime? FechaActualizacion,
    UnidadEdadPaciente UnidadEdadPaciente
);

public sealed record GuardarCirugiaRequest(
    DateOnly Fecha,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    string Paciente,
    int? EdadPaciente,
    TipoPaciente TipoPaciente,
    string Diagnostico,
    string Cirujano,
    string? Instrumentista,
    string? Anestesiologo,
    string? Circulante,
    string? ContenedorInstrumental,
    int QuirofanoId,
    string Procedimiento,
    TipoCirugia TipoCirugia,
    EstadoCirugia Estado,
    string? Observaciones,
    UnidadEdadPaciente UnidadEdadPaciente = UnidadEdadPaciente.Anos
);
