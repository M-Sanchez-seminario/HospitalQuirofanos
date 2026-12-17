namespace HospitalQuirofanos.API.Domain.Entities;

public sealed class Especialidad
{
    public int Id { get; set; }

    public string Nombre { get; set; } =
        string.Empty;

    public bool Activa { get; set; } = true;

    public ICollection<Medico> Medicos { get; set; } =
        new List<Medico>();
}