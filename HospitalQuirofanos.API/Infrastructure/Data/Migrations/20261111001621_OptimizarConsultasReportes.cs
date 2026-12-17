using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class OptimizarConsultasReportes : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_personal_frecuente_sugerencias",
                table: "nombres_personal_frecuentes",
                columns: new[] { "campo", "usos", "nombre" },
                descending: new[] { false, true, false },
                filter: "usos >= 5");

            migrationBuilder.CreateIndex(
                name: "ix_cirugias_fecha_hora_id",
                table: "cirugias",
                columns: new[] { "fecha", "hora_inicio", "id" });
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_personal_frecuente_sugerencias",
                table: "nombres_personal_frecuentes");

            migrationBuilder.DropIndex(
                name: "ix_cirugias_fecha_hora_id",
                table: "cirugias");
        }
    }
}
