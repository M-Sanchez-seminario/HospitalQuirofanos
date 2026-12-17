using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class InicialPostgreSql : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "especialidades",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_especialidades", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pacientes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    numero_historia_clinica = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    nombres = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    apellidos = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    documento_identidad = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    fecha_nacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    fecha_creacion_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pacientes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "quirofanos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    sector = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    habilitado = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    motivo_inhabilitacion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quirofanos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medicos",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    matricula_profesional = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    nombres = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    apellidos = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    especialidad_id = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medicos", x => x.id);
                    table.ForeignKey(
                        name: "FK_medicos_especialidades_especialidad_id",
                        column: x => x.especialidad_id,
                        principalTable: "especialidades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cirugias",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    hora_inicio = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    hora_fin = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    paciente_id = table.Column<long>(type: "bigint", nullable: false),
                    cirujano_id = table.Column<long>(type: "bigint", nullable: false),
                    quirofano_id = table.Column<int>(type: "integer", nullable: false),
                    procedimiento = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    observaciones = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fecha_creacion_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    fecha_actualizacion_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cirugias", x => x.id);
                    table.CheckConstraint("ck_cirugias_horario", "hora_fin > hora_inicio");
                    table.ForeignKey(
                        name: "FK_cirugias_medicos_cirujano_id",
                        column: x => x.cirujano_id,
                        principalTable: "medicos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cirugias_pacientes_paciente_id",
                        column: x => x.paciente_id,
                        principalTable: "pacientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cirugias_quirofanos_quirofano_id",
                        column: x => x.quirofano_id,
                        principalTable: "quirofanos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "especialidades",
                columns: new[] { "id", "activa", "nombre" },
                values: new object[,]
                {
                    { 1, true, "Cirugía general" },
                    { 2, true, "Traumatología" },
                    { 3, true, "Urología" },
                    { 4, true, "Ginecología" },
                    { 5, true, "Anestesiología" }
                });

            migrationBuilder.InsertData(
                table: "quirofanos",
                columns: new[] { "id", "habilitado", "motivo_inhabilitacion", "nombre", "sector" },
                values: new object[,]
                {
                    { 1, true, null, "Quirófano 1", "Bloque A" },
                    { 2, true, null, "Quirófano 2", "Bloque A" },
                    { 3, true, null, "Quirófano 3", "Bloque B" },
                    { 4, true, null, "Quirófano 4", "Bloque B" }
                });

            migrationBuilder.InsertData(
                table: "quirofanos",
                columns: new[] { "id", "motivo_inhabilitacion", "nombre", "sector" },
                values: new object[] { 5, "Mantenimiento programado", "Quirófano 5", "Bloque C" });

            migrationBuilder.CreateIndex(
                name: "IX_cirugias_cirujano_id",
                table: "cirugias",
                column: "cirujano_id");

            migrationBuilder.CreateIndex(
                name: "ix_cirugias_fecha_cirujano",
                table: "cirugias",
                columns: new[] { "fecha", "cirujano_id", "hora_inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_cirugias_fecha_estado",
                table: "cirugias",
                columns: new[] { "fecha", "estado" });

            migrationBuilder.CreateIndex(
                name: "ix_cirugias_fecha_quirofano",
                table: "cirugias",
                columns: new[] { "fecha", "quirofano_id", "hora_inicio" });

            migrationBuilder.CreateIndex(
                name: "IX_cirugias_paciente_id",
                table: "cirugias",
                column: "paciente_id");

            migrationBuilder.CreateIndex(
                name: "IX_cirugias_quirofano_id",
                table: "cirugias",
                column: "quirofano_id");

            migrationBuilder.CreateIndex(
                name: "ux_especialidades_nombre",
                table: "especialidades",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_medicos_especialidad",
                table: "medicos",
                column: "especialidad_id");

            migrationBuilder.CreateIndex(
                name: "ux_medicos_matricula",
                table: "medicos",
                column: "matricula_profesional",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_pacientes_documento",
                table: "pacientes",
                column: "documento_identidad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_pacientes_historia",
                table: "pacientes",
                column: "numero_historia_clinica",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_quirofanos_nombre",
                table: "quirofanos",
                column: "nombre",
                unique: true);
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cirugias");

            migrationBuilder.DropTable(
                name: "medicos");

            migrationBuilder.DropTable(
                name: "pacientes");

            migrationBuilder.DropTable(
                name: "quirofanos");

            migrationBuilder.DropTable(
                name: "especialidades");
        }
    }
}
