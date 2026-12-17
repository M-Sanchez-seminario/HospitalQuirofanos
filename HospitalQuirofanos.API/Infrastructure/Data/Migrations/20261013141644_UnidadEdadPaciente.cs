using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class UnidadEdadPaciente : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "unidad_edad_paciente",
                table: "cirugias",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "Anos");
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "unidad_edad_paciente",
                table: "cirugias");
        }
    }
}
