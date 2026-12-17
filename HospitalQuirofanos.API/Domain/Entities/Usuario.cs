namespace HospitalQuirofanos.API.Domain.Entities;
public sealed class Usuario
{
    public long Id { get; set; }
    public string Cuenta { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Rol { get; set; } = "Registro";
    public string PasswordHash { get; set; } = "";
    public bool Activo { get; set; } = true;
    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHastaUtc { get; set; }
    public string VersionSesion { get; set; } = Guid.NewGuid().ToString();
}
