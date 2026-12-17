using System;
using HospitalQuirofanos.API.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{
    [DbContext(typeof(HospitalQuirofanosDbContext))]
    [Migration("20261111001621_OptimizarConsultasReportes")]
    partial class OptimizarConsultasReportes
    {

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.10")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Cirugia", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<long?>("AnestesiologoId")
                        .HasColumnType("bigint")
                        .HasColumnName("anestesiologo_id");

                    b.Property<string>("AnestesiologoNombre")
                        .HasMaxLength(240)
                        .HasColumnType("character varying(240)")
                        .HasColumnName("anestesiologo_nombre");

                    b.Property<string>("Circulante")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("circulante");

                    b.Property<long?>("CirujanoId")
                        .HasColumnType("bigint")
                        .HasColumnName("cirujano_id");

                    b.Property<string>("CirujanoNombre")
                        .IsRequired()
                        .HasMaxLength(240)
                        .HasColumnType("character varying(240)")
                        .HasColumnName("cirujano_nombre");

                    b.Property<string>("ContenedorInstrumental")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("contenedor_instrumental");

                    b.Property<string>("Diagnostico")
                        .HasMaxLength(500)
                        .HasColumnType("character varying(500)")
                        .HasColumnName("diagnostico");

                    b.Property<int?>("EdadPaciente")
                        .HasColumnType("integer")
                        .HasColumnName("edad_paciente");

                    b.Property<string>("Estado")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("estado");

                    b.Property<DateOnly>("Fecha")
                        .HasColumnType("date")
                        .HasColumnName("fecha");

                    b.Property<DateTime?>("FechaActualizacionUtc")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("fecha_actualizacion_utc");

                    b.Property<DateTime>("FechaCreacionUtc")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("fecha_creacion_utc")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<TimeOnly>("HoraFin")
                        .HasColumnType("time without time zone")
                        .HasColumnName("hora_fin");

                    b.Property<TimeOnly>("HoraInicio")
                        .HasColumnType("time without time zone")
                        .HasColumnName("hora_inicio");

                    b.Property<string>("Instrumentista")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("instrumentista");

                    b.Property<string>("Observaciones")
                        .HasMaxLength(1000)
                        .HasColumnType("character varying(1000)")
                        .HasColumnName("observaciones");

                    b.Property<long?>("PacienteId")
                        .HasColumnType("bigint")
                        .HasColumnName("paciente_id");

                    b.Property<string>("PacienteNombre")
                        .IsRequired()
                        .HasMaxLength(240)
                        .HasColumnType("character varying(240)")
                        .HasColumnName("paciente_nombre");

                    b.Property<string>("Procedimiento")
                        .IsRequired()
                        .HasMaxLength(250)
                        .HasColumnType("character varying(250)")
                        .HasColumnName("procedimiento");

                    b.Property<int>("QuirofanoId")
                        .HasColumnType("integer")
                        .HasColumnName("quirofano_id");

                    b.Property<string>("TipoCirugia")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("tipo_cirugia");

                    b.Property<string>("TipoPaciente")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("tipo_paciente");

                    b.Property<string>("UnidadEdadPaciente")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasMaxLength(10)
                        .HasColumnType("character varying(10)")
                        .HasDefaultValue("Anos")
                        .HasColumnName("unidad_edad_paciente");

                    b.Property<uint>("Version")
                        .IsConcurrencyToken()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("xid")
                        .HasColumnName("xmin");

                    b.HasKey("Id");

                    b.HasIndex("AnestesiologoId");

                    b.HasIndex("CirujanoId");

                    b.HasIndex("PacienteId");

                    b.HasIndex("QuirofanoId");

                    b.HasIndex("Fecha", "Estado")
                        .HasDatabaseName("ix_cirugias_fecha_estado");

                    b.HasIndex("Fecha", "AnestesiologoId", "HoraInicio")
                        .HasDatabaseName("ix_cirugias_fecha_anestesiologo");

                    b.HasIndex("Fecha", "CirujanoId", "HoraInicio")
                        .HasDatabaseName("ix_cirugias_fecha_cirujano");

                    b.HasIndex("Fecha", "HoraInicio", "Id")
                        .HasDatabaseName("ix_cirugias_fecha_hora_id");

                    b.HasIndex("Fecha", "QuirofanoId", "HoraInicio")
                        .HasDatabaseName("ix_cirugias_fecha_quirofano");

                    b.ToTable("cirugias", null, t =>
                        {
                            t.HasCheckConstraint("ck_cirugias_horario", "hora_fin > hora_inicio");
                        });
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Especialidad", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<bool>("Activa")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("activa");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("nombre");

                    b.HasKey("Id");

                    b.HasIndex("Nombre")
                        .IsUnique()
                        .HasDatabaseName("ux_especialidades_nombre");

                    b.ToTable("especialidades", (string)null);

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Activa = true,
                            Nombre = "Cirugía general"
                        },
                        new
                        {
                            Id = 2,
                            Activa = true,
                            Nombre = "Traumatología"
                        },
                        new
                        {
                            Id = 3,
                            Activa = true,
                            Nombre = "Urología"
                        },
                        new
                        {
                            Id = 4,
                            Activa = true,
                            Nombre = "Ginecología"
                        },
                        new
                        {
                            Id = 5,
                            Activa = true,
                            Nombre = "Anestesiología"
                        },
                        new
                        {
                            Id = 6,
                            Activa = true,
                            Nombre = "Oftalmología"
                        });
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Medico", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("activo");

                    b.Property<string>("Apellidos")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("apellidos");

                    b.Property<int>("EspecialidadId")
                        .HasColumnType("integer")
                        .HasColumnName("especialidad_id");

                    b.Property<string>("Nombres")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("nombres");

                    b.HasKey("Id");

                    b.HasIndex("EspecialidadId")
                        .HasDatabaseName("ix_medicos_especialidad");

                    b.ToTable("medicos", (string)null);
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.NombrePersonalFrecuente", b =>
                {
                    b.Property<string>("Campo")
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("campo");

                    b.Property<string>("Clave")
                        .HasMaxLength(240)
                        .HasColumnType("character varying(240)")
                        .HasColumnName("clave");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(240)
                        .HasColumnType("character varying(240)")
                        .HasColumnName("nombre");

                    b.Property<long>("Usos")
                        .HasColumnType("bigint")
                        .HasColumnName("usos");

                    b.HasKey("Campo", "Clave");

                    b.HasIndex("Campo", "Usos", "Nombre")
                        .IsDescending(false, true, false)
                        .HasDatabaseName("ix_personal_frecuente_sugerencias")
                        .HasFilter("usos >= 5");

                    b.ToTable("nombres_personal_frecuentes", (string)null);
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Paciente", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("activo");

                    b.Property<string>("Apellidos")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("apellidos");

                    b.Property<string>("DocumentoIdentidad")
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("documento_identidad");

                    b.Property<DateTime>("FechaCreacionUtc")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("fecha_creacion_utc")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<DateOnly?>("FechaNacimiento")
                        .HasColumnType("date")
                        .HasColumnName("fecha_nacimiento");

                    b.Property<string>("Nombres")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("nombres");

                    b.Property<string>("NumeroHistoriaClinica")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("numero_historia_clinica");

                    b.HasKey("Id");

                    b.HasIndex("DocumentoIdentidad")
                        .IsUnique()
                        .HasDatabaseName("ux_pacientes_documento");

                    b.HasIndex("NumeroHistoriaClinica")
                        .IsUnique()
                        .HasDatabaseName("ux_pacientes_historia");

                    b.ToTable("pacientes", (string)null);
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Quirofano", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));

                    b.Property<bool>("Habilitado")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("habilitado");

                    b.Property<string>("MotivoInhabilitacion")
                        .HasMaxLength(250)
                        .HasColumnType("character varying(250)")
                        .HasColumnName("motivo_inhabilitacion");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("nombre");

                    b.Property<string>("Sector")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("sector");

                    b.HasKey("Id");

                    b.HasIndex("Nombre")
                        .IsUnique()
                        .HasDatabaseName("ux_quirofanos_nombre");

                    b.ToTable("quirofanos", (string)null);

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Habilitado = true,
                            Nombre = "Quirófano 1",
                            Sector = "Bloque A"
                        },
                        new
                        {
                            Id = 2,
                            Habilitado = true,
                            Nombre = "Quirófano 2",
                            Sector = "Bloque A"
                        },
                        new
                        {
                            Id = 3,
                            Habilitado = true,
                            Nombre = "Quirófano 3",
                            Sector = "Bloque B"
                        },
                        new
                        {
                            Id = 4,
                            Habilitado = true,
                            Nombre = "Quirófano 4",
                            Sector = "Bloque B"
                        },
                        new
                        {
                            Id = 5,
                            Habilitado = true,
                            Nombre = "Quirófano 5",
                            Sector = "Oftalmología"
                        });
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Usuario", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<bool>("Activo")
                        .HasColumnType("boolean");

                    b.Property<DateTime?>("BloqueadoHastaUtc")
                        .HasColumnType("timestamp with time zone");

                    b.Property<string>("Cuenta")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)");

                    b.Property<int>("IntentosFallidos")
                        .HasColumnType("integer");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(160)
                        .HasColumnType("character varying(160)");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("character varying(500)");

                    b.Property<string>("Rol")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)");

                    b.Property<string>("VersionSesion")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)");

                    b.HasKey("Id");

                    b.HasIndex("Cuenta")
                        .IsUnique();

                    b.ToTable("usuarios", (string)null);
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Cirugia", b =>
                {
                    b.HasOne("HospitalQuirofanos.API.Domain.Entities.Medico", "Anestesiologo")
                        .WithMany("CirugiasComoAnestesiologo")
                        .HasForeignKey("AnestesiologoId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("HospitalQuirofanos.API.Domain.Entities.Medico", "Cirujano")
                        .WithMany("CirugiasComoCirujano")
                        .HasForeignKey("CirujanoId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("HospitalQuirofanos.API.Domain.Entities.Paciente", "Paciente")
                        .WithMany("Cirugias")
                        .HasForeignKey("PacienteId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("HospitalQuirofanos.API.Domain.Entities.Quirofano", "Quirofano")
                        .WithMany("Cirugias")
                        .HasForeignKey("QuirofanoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Anestesiologo");

                    b.Navigation("Cirujano");

                    b.Navigation("Paciente");

                    b.Navigation("Quirofano");
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Medico", b =>
                {
                    b.HasOne("HospitalQuirofanos.API.Domain.Entities.Especialidad", "Especialidad")
                        .WithMany("Medicos")
                        .HasForeignKey("EspecialidadId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Especialidad");
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Especialidad", b =>
                {
                    b.Navigation("Medicos");
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Medico", b =>
                {
                    b.Navigation("CirugiasComoAnestesiologo");

                    b.Navigation("CirugiasComoCirujano");
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Paciente", b =>
                {
                    b.Navigation("Cirugias");
                });

            modelBuilder.Entity("HospitalQuirofanos.API.Domain.Entities.Quirofano", b =>
                {
                    b.Navigation("Cirugias");
                });
#pragma warning restore 612, 618
        }
    }
}
