using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class ConfigurarHorariosYOftalmologia : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "especialidades",
                columns: new[] { "id", "activa", "nombre" },
                values: new object[] { 6, true, "Oftalmología" });

            migrationBuilder.UpdateData(
                table: "quirofanos",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "motivo_inhabilitacion", "sector" },
                values: new object[] { null, "Oftalmología" });
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "especialidades",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "quirofanos",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "motivo_inhabilitacion", "sector" },
                values: new object[] { "Mantenimiento programado", "Bloque C" });
        }
    }
}
