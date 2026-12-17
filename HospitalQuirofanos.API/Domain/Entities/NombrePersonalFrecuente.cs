namespace HospitalQuirofanos.API.Domain.Entities;

public sealed class NombrePersonalFrecuente
{
    public string Campo { get; set; } = "";
    public string Clave { get; set; } = "";
    public string Nombre { get; set; } = "";
    public long Usos { get; set; }
}
