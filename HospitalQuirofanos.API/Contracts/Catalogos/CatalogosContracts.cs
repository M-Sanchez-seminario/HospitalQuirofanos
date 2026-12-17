namespace HospitalQuirofanos.API.Contracts.Catalogos;

public sealed record EspecialidadDto(
    int Id,
    string Nombre,
    bool Activa
);

public sealed record QuirofanoDto(
    int Id,
    string Nombre,
    string Sector,
    bool Habilitado,
    string? MotivoInhabilitacion
);

public sealed record MedicoDto(
    long Id,
    string Nombres,
    string Apellidos,
    string NombreCompleto,
    int EspecialidadId,
    string Especialidad,
    bool Activo
);

public sealed record PacienteDto(
    long Id,
    string NumeroHistoriaClinica,
    string Nombres,
    string Apellidos,
    string NombreCompleto,
    string? DocumentoIdentidad,
    DateOnly? FechaNacimiento,
    bool Activo
);