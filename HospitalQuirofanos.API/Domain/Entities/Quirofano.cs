namespace HospitalQuirofanos.API.Domain.Entities;

public sealed class Quirofano
{
    public int Id { get; set; }

    public string Nombre { get; set; } =
        string.Empty;

    public string Sector { get; set; } =
        string.Empty;

    public bool Habilitado { get; set; } = true;

    public string? MotivoInhabilitacion { get; set; }

    public ICollection<Cirugia> Cirugias { get; set; } =
        new List<Cirugia>();
}