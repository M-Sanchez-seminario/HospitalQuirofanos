using HospitalQuirofanos.API.Domain.Entities;
using HospitalQuirofanos.API.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HospitalQuirofanos.API.Infrastructure.Data;

public sealed class HospitalQuirofanosDbContext(
    DbContextOptions<HospitalQuirofanosDbContext> options)
    : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<NombrePersonalFrecuente> NombresPersonal => Set<NombrePersonalFrecuente>();
    public DbSet<Paciente> Pacientes =>
        Set<Paciente>();

    public DbSet<Especialidad> Especialidades =>
        Set<Especialidad>();

    public DbSet<Medico> Medicos =>
        Set<Medico>();

    public DbSet<Quirofano> Quirofanos =>
        Set<Quirofano>();

    public DbSet<Cirugia> Cirugias =>
        Set<Cirugia>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        var personal = modelBuilder.Entity<NombrePersonalFrecuente>();
        personal.ToTable("nombres_personal_frecuentes");
        personal.HasKey(x => new { x.Campo, x.Clave });
        personal.Property(x => x.Campo).HasColumnName("campo").HasMaxLength(30);
        personal.Property(x => x.Clave).HasColumnName("clave").HasMaxLength(240);
        personal.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(240).IsRequired();
        personal.Property(x => x.Usos).HasColumnName("usos");
        personal.HasIndex(x => new { x.Campo, x.Usos, x.Nombre })
            .IsDescending(false, true, false).HasFilter("usos >= 5")
            .HasDatabaseName("ix_personal_frecuente_sugerencias");
        var usuario = modelBuilder.Entity<Usuario>();
        usuario.ToTable("usuarios");
        usuario.HasKey(x => x.Id);
        usuario.Property(x => x.Cuenta).HasMaxLength(100).IsRequired();
        usuario.HasIndex(x => x.Cuenta).IsUnique();
        usuario.Property(x => x.Nombre).HasMaxLength(160).IsRequired();
        usuario.Property(x => x.Rol).HasMaxLength(30).IsRequired();
        usuario.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
        usuario.Property(x => x.VersionSesion).HasMaxLength(50).IsRequired();

        ConfigurarEspecialidad(modelBuilder);
        ConfigurarPaciente(modelBuilder);
        ConfigurarMedico(modelBuilder);
        ConfigurarQuirofano(modelBuilder);
        ConfigurarCirugia(modelBuilder);
    }

    private static void ConfigurarEspecialidad(
        ModelBuilder modelBuilder)
    {
        var entidad =
            modelBuilder.Entity<Especialidad>();

        entidad.ToTable("especialidades");

        entidad.HasKey(x => x.Id);

        entidad.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        entidad.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();

        entidad.Property(x => x.Activa)
            .HasColumnName("activa")
            .HasDefaultValue(true);

        entidad.HasIndex(x => x.Nombre)
            .IsUnique()
            .HasDatabaseName(
                "ux_especialidades_nombre");

        entidad.HasData(
            new Especialidad
            {
                Id = 1,
                Nombre = "Cirugía general",
                Activa = true
            },
            new Especialidad
            {
                Id = 2,
                Nombre = "Traumatología",
                Activa = true
            },
            new Especialidad
            {
                Id = 3,
                Nombre = "Urología",
                Activa = true
            },
            new Especialidad
            {
                Id = 4,
                Nombre = "Ginecología",
                Activa = true
            },
            new Especialidad
            {
                Id = 5,
                Nombre = "Anestesiología",
                Activa = true
            },
            new Especialidad
            {
                Id = 6,
                Nombre = "Oftalmología",
                Activa = true
            }
        );
    }

    private static void ConfigurarPaciente(
        ModelBuilder modelBuilder)
    {
        var entidad =
            modelBuilder.Entity<Paciente>();

        entidad.ToTable("pacientes");

        entidad.HasKey(x => x.Id);

        entidad.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        entidad.Property(
                x => x.NumeroHistoriaClinica)
            .HasColumnName(
                "numero_historia_clinica")
            .HasMaxLength(30)
            .IsRequired();

        entidad.Property(x => x.Nombres)
            .HasColumnName("nombres")
            .HasMaxLength(120)
            .IsRequired();

        entidad.Property(x => x.Apellidos)
            .HasColumnName("apellidos")
            .HasMaxLength(120)
            .IsRequired();

        entidad.Property(
                x => x.DocumentoIdentidad)
            .HasColumnName(
                "documento_identidad")
            .HasMaxLength(30);

        entidad.Property(
                x => x.FechaNacimiento)
            .HasColumnName(
                "fecha_nacimiento")
            .HasColumnType("date");

        entidad.Property(x => x.Activo)
            .HasColumnName("activo")
            .HasDefaultValue(true);

        entidad.Property(
                x => x.FechaCreacionUtc)
            .HasColumnName(
                "fecha_creacion_utc")
            .HasColumnType(
                "timestamp with time zone")
            .HasDefaultValueSql(
                "CURRENT_TIMESTAMP");

        entidad.HasIndex(
                x => x.NumeroHistoriaClinica)
            .IsUnique()
            .HasDatabaseName(
                "ux_pacientes_historia");

        entidad.HasIndex(
                x => x.DocumentoIdentidad)
            .IsUnique()
            .HasDatabaseName(
                "ux_pacientes_documento");
    }

    private static void ConfigurarMedico(
        ModelBuilder modelBuilder)
    {
        var entidad =
            modelBuilder.Entity<Medico>();

        entidad.ToTable("medicos");

        entidad.HasKey(x => x.Id);

        entidad.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        entidad.Property(x => x.Nombres)
            .HasColumnName("nombres")
            .HasMaxLength(120)
            .IsRequired();

        entidad.Property(x => x.Apellidos)
            .HasColumnName("apellidos")
            .HasMaxLength(120)
            .IsRequired();

        entidad.Property(
                x => x.EspecialidadId)
            .HasColumnName(
                "especialidad_id");

        entidad.Property(x => x.Activo)
            .HasColumnName("activo")
            .HasDefaultValue(true);

        entidad.HasIndex(x => x.EspecialidadId)
            .HasDatabaseName(
                "ix_medicos_especialidad");

        entidad.HasOne(x => x.Especialidad)
            .WithMany(x => x.Medicos)
            .HasForeignKey(
                x => x.EspecialidadId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarQuirofano(
        ModelBuilder modelBuilder)
    {
        var entidad =
            modelBuilder.Entity<Quirofano>();

        entidad.ToTable("quirofanos");

        entidad.HasKey(x => x.Id);

        entidad.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        entidad.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(80)
            .IsRequired();

        entidad.Property(x => x.Sector)
            .HasColumnName("sector")
            .HasMaxLength(80)
            .IsRequired();

        entidad.Property(x => x.Habilitado)
            .HasColumnName("habilitado")
            .HasDefaultValue(true);

        entidad.Property(
                x => x.MotivoInhabilitacion)
            .HasColumnName(
                "motivo_inhabilitacion")
            .HasMaxLength(250);

        entidad.HasIndex(x => x.Nombre)
            .IsUnique()
            .HasDatabaseName(
                "ux_quirofanos_nombre");

        entidad.HasData(
            new Quirofano
            {
                Id = 1,
                Nombre = "Quirófano 1",
                Sector = "Bloque A",
                Habilitado = true
            },
            new Quirofano
            {
                Id = 2,
                Nombre = "Quirófano 2",
                Sector = "Bloque A",
                Habilitado = true
            },
            new Quirofano
            {
                Id = 3,
                Nombre = "Quirófano 3",
                Sector = "Bloque B",
                Habilitado = true
            },
            new Quirofano
            {
                Id = 4,
                Nombre = "Quirófano 4",
                Sector = "Bloque B",
                Habilitado = true
            },
            new Quirofano
            {
                Id = 5,
                Nombre = "Quirófano 5",
                Sector = "Oftalmología",
                Habilitado = true,
                MotivoInhabilitacion = null
            }
        );
    }

    private static void ConfigurarCirugia(
        ModelBuilder modelBuilder)
    {
        var entidad =
            modelBuilder.Entity<Cirugia>();

        entidad.ToTable(
            "cirugias",
            tabla =>
            {
                tabla.HasCheckConstraint(
                    "ck_cirugias_horario",
                    "hora_fin > hora_inicio");
            });

        entidad.HasKey(x => x.Id);

        entidad.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        entidad.Property(x => x.Fecha)
            .HasColumnName("fecha")
            .HasColumnType("date")
            .IsRequired();

        entidad.Property(x => x.HoraInicio)
            .HasColumnName("hora_inicio")
            .HasColumnType(
                "time without time zone")
            .IsRequired();

        entidad.Property(x => x.HoraFin)
            .HasColumnName("hora_fin")
            .HasColumnType(
                "time without time zone")
            .IsRequired();

        entidad.Property(x => x.PacienteId)
            .HasColumnName("paciente_id");

        entidad.Property(x => x.PacienteNombre)
            .HasColumnName("paciente_nombre")
            .HasMaxLength(240)
            .IsRequired();

        entidad.Property(x => x.UnidadEdadPaciente)
            .HasColumnName("unidad_edad_paciente")
            .HasConversion<string>()
            .HasMaxLength(10)
            .HasDefaultValue(UnidadEdadPaciente.Anos);

        entidad.Property(x => x.EdadPaciente)
            .HasColumnName("edad_paciente");

        entidad.Property(x => x.TipoPaciente)
            .HasColumnName("tipo_paciente")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        entidad.Property(x => x.Diagnostico)
            .HasColumnName("diagnostico")
            .HasMaxLength(500);

        entidad.Property(x => x.CirujanoId)
            .HasColumnName("cirujano_id");

        entidad.Property(x => x.CirujanoNombre)
            .HasColumnName("cirujano_nombre")
            .HasMaxLength(240)
            .IsRequired();

        entidad.Property(x => x.Instrumentista)
            .HasColumnName("instrumentista")
            .HasMaxLength(200);

        entidad.Property(x => x.AnestesiologoId)
            .HasColumnName("anestesiologo_id");

        entidad.Property(x => x.AnestesiologoNombre)
            .HasColumnName("anestesiologo_nombre")
            .HasMaxLength(240);

        entidad.Property(x => x.Circulante)
            .HasColumnName("circulante")
            .HasMaxLength(200);

        entidad.Property(x => x.ContenedorInstrumental)
            .HasColumnName("contenedor_instrumental")
            .HasMaxLength(200);

        entidad.Property(x => x.QuirofanoId)
            .HasColumnName("quirofano_id");

        entidad.Property(x => x.Procedimiento)
            .HasColumnName("procedimiento")
            .HasMaxLength(250)
            .IsRequired();

        entidad.Property(x => x.Observaciones)
            .HasColumnName("observaciones")
            .HasMaxLength(1000);

        entidad.Property(x => x.TipoCirugia)
            .HasColumnName("tipo_cirugia")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        entidad.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        entidad.Property(
                x => x.FechaCreacionUtc)
            .HasColumnName(
                "fecha_creacion_utc")
            .HasColumnType(
                "timestamp with time zone")
            .HasDefaultValueSql(
                "CURRENT_TIMESTAMP");

        entidad.Property(
                x => x.FechaActualizacionUtc)
            .HasColumnName(
                "fecha_actualizacion_utc")
            .HasColumnType(
                "timestamp with time zone");

        entidad.Property(x => x.Version)
            .IsRowVersion();

        entidad.HasOne(x => x.Paciente)
            .WithMany(x => x.Cirugias)
            .HasForeignKey(x => x.PacienteId)
            .OnDelete(DeleteBehavior.Restrict);

        entidad.HasOne(x => x.Cirujano)
            .WithMany(
                x => x.CirugiasComoCirujano)
            .HasForeignKey(x => x.CirujanoId)
            .OnDelete(DeleteBehavior.Restrict);

        entidad.HasOne(x => x.Anestesiologo)
            .WithMany(
                x => x.CirugiasComoAnestesiologo)
            .HasForeignKey(x => x.AnestesiologoId)
            .OnDelete(DeleteBehavior.Restrict);

        entidad.HasOne(x => x.Quirofano)
            .WithMany(x => x.Cirugias)
            .HasForeignKey(x => x.QuirofanoId)
            .OnDelete(DeleteBehavior.Restrict);

        entidad.HasIndex(
                x => new
                {
                    x.Fecha,
                    x.QuirofanoId,
                    x.HoraInicio
                })
            .HasDatabaseName(
                "ix_cirugias_fecha_quirofano");

        entidad.HasIndex(
                x => new
                {
                    x.Fecha,
                    x.CirujanoId,
                    x.HoraInicio
                })
            .HasDatabaseName(
                "ix_cirugias_fecha_cirujano");

        entidad.HasIndex(
                x => new
                {
                    x.Fecha,
                    x.AnestesiologoId,
                    x.HoraInicio
                })
            .HasDatabaseName(
                "ix_cirugias_fecha_anestesiologo");

        entidad.HasIndex(
                x => new
                {
                    x.Fecha,
                    x.Estado
                })
            .HasDatabaseName(
                "ix_cirugias_fecha_estado");

        entidad.HasIndex(x => new { x.Fecha, x.HoraInicio, x.Id })
            .HasDatabaseName("ix_cirugias_fecha_hora_id");
    }

    public override Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var fechaActual = DateTime.UtcNow;

        foreach (
            var entrada in ChangeTracker
                .Entries<Cirugia>())
        {
            if (entrada.State == EntityState.Added)
            {
                entrada.Entity.FechaCreacionUtc =
                    fechaActual;
            }

            if (entrada.State == EntityState.Modified)
            {
                entrada.Entity.FechaActualizacionUtc =
                    fechaActual;
            }
        }

        return base.SaveChangesAsync(
            cancellationToken);
    }
}
