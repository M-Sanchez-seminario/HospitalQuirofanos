using HospitalQuirofanos.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalQuirofanos.API.Infrastructure.Data;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(
        HospitalQuirofanosDbContext context,
        CancellationToken cancellationToken = default)
    {
        if (!await context.Medicos.AnyAsync(cancellationToken))
        {
            context.Medicos.AddRange(
                new Medico
                {
                    Nombres = "Carlos",
                    Apellidos = "Rojas",
                    EspecialidadId = 1,
                    Activo = true
                },
                new Medico
                {
                    Nombres = "Silvia",
                    Apellidos = "Pérez",
                    EspecialidadId = 1,
                    Activo = true
                },
                new Medico
                {
                    Nombres = "Luis",
                    Apellidos = "Fernández",
                    EspecialidadId = 2,
                    Activo = true
                },
                new Medico
                {
                    Nombres = "Javier",
                    Apellidos = "Flores",
                    EspecialidadId = 2,
                    Activo = true
                },
                new Medico
                {
                    Nombres = "Marco",
                    Apellidos = "Vargas",
                    EspecialidadId = 3,
                    Activo = true
                },
                new Medico
                {
                    Nombres = "Elena",
                    Apellidos = "Cruz",
                    EspecialidadId = 4,
                    Activo = true
                }
            );

            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.Pacientes.AnyAsync(cancellationToken))
        {
            var fechaCreacion = DateTime.UtcNow;

            context.Pacientes.AddRange(
                CrearPaciente(
                    "HC-0001",
                    "María",
                    "López",
                    fechaCreacion),
                CrearPaciente(
                    "HC-0002",
                    "José",
                    "Martínez",
                    fechaCreacion),
                CrearPaciente(
                    "HC-0003",
                    "Daniel",
                    "Choque",
                    fechaCreacion),
                CrearPaciente(
                    "HC-0004",
                    "Ana",
                    "Vargas",
                    fechaCreacion),
                CrearPaciente(
                    "HC-0005",
                    "Roberto",
                    "Arce",
                    fechaCreacion),
                CrearPaciente(
                    "HC-0006",
                    "Carla",
                    "Torres",
                    fechaCreacion),
                CrearPaciente(
                    "HC-0007",
                    "Miguel",
                    "Quispe",
                    fechaCreacion)
            );

            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static Paciente CrearPaciente(
        string historiaClinica,
        string nombres,
        string apellidos,
        DateTime fechaCreacion)
    {
        return new Paciente
        {
            NumeroHistoriaClinica = historiaClinica,
            Nombres = nombres,
            Apellidos = apellidos,
            DocumentoIdentidad = null,
            FechaNacimiento = null,
            Activo = true,
            FechaCreacionUtc = fechaCreacion
        };
    }
}