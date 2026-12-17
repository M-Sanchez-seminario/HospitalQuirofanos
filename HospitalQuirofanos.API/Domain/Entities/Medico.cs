namespace HospitalQuirofanos.API.Domain.Entities;

public sealed class Medico
{
    public long Id { get; set; }

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public int EspecialidadId { get; set; }

    public Especialidad Especialidad { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public ICollection<Cirugia> CirugiasComoCirujano { get; set; } =
        new List<Cirugia>();

    public ICollection<Cirugia> CirugiasComoAnestesiologo { get; set; } =
        new List<Cirugia>();
}
