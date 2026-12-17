using HospitalQuirofanos.API.Domain.Enums;

namespace HospitalQuirofanos.API.Domain.Entities;

public sealed class Cirugia
{
    public long Id { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public long? PacienteId { get; set; }

    public Paciente? Paciente { get; set; }

    public string PacienteNombre { get; set; } =
        string.Empty;

    public int? EdadPaciente { get; set; }
    public UnidadEdadPaciente UnidadEdadPaciente { get; set; } = UnidadEdadPaciente.Anos;

    public TipoPaciente TipoPaciente { get; set; } = TipoPaciente.Sus;

    public string? Diagnostico { get; set; }

    public long? CirujanoId { get; set; }

    public Medico? Cirujano { get; set; }

    public string CirujanoNombre { get; set; } =
        string.Empty;

    public string? Instrumentista { get; set; }

    public long? AnestesiologoId { get; set; }

    public Medico? Anestesiologo { get; set; }

    public string? AnestesiologoNombre { get; set; }

    public string? Circulante { get; set; }

    public string? ContenedorInstrumental { get; set; }

    public int QuirofanoId { get; set; }

    public Quirofano Quirofano { get; set; } =
        null!;

    public string Procedimiento { get; set; } =
        string.Empty;

    public string? Observaciones { get; set; }

    public TipoCirugia TipoCirugia { get; set; } = TipoCirugia.Planificada;

    public EstadoCirugia Estado { get; set; } =
        EstadoCirugia.Programada;

    public DateTime FechaCreacionUtc { get; set; } =
        DateTime.UtcNow;

    public DateTime? FechaActualizacionUtc { get; set; }

    public uint Version { get; private set; }
}
