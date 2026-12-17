namespace HospitalQuirofanos.API.Domain.Entities;

public sealed class Paciente
{
    public long Id { get; set; }

    public string NumeroHistoriaClinica { get; set; } =
        string.Empty;

    public string Nombres { get; set; } =
        string.Empty;

    public string Apellidos { get; set; } =
        string.Empty;

    public string? DocumentoIdentidad { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacionUtc { get; set; } =
        DateTime.UtcNow;

    public ICollection<Cirugia> Cirugias { get; set; } =
        new List<Cirugia>();
}