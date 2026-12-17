using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class AgregarDatosClinicosYAnestesiologo : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "anestesiologo_id",
                table: "cirugias",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "diagnostico",
                table: "cirugias",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "edad_paciente",
                table: "cirugias",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_cirugias_anestesiologo_id",
                table: "cirugias",
                column: "anestesiologo_id");

            migrationBuilder.CreateIndex(
                name: "ix_cirugias_fecha_anestesiologo",
                table: "cirugias",
                columns: new[] { "fecha", "anestesiologo_id", "hora_inicio" });

            migrationBuilder.AddForeignKey(
                name: "FK_cirugias_medicos_anestesiologo_id",
                table: "cirugias",
                column: "anestesiologo_id",
                principalTable: "medicos",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cirugias_medicos_anestesiologo_id",
                table: "cirugias");

            migrationBuilder.DropIndex(
                name: "IX_cirugias_anestesiologo_id",
                table: "cirugias");

            migrationBuilder.DropIndex(
                name: "ix_cirugias_fecha_anestesiologo",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "anestesiologo_id",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "diagnostico",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "edad_paciente",
                table: "cirugias");
        }
    }
}
