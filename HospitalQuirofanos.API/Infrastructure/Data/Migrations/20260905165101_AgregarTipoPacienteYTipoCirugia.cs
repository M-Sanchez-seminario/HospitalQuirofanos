using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class AgregarTipoPacienteYTipoCirugia : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "tipo_cirugia",
                table: "cirugias",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "SinEspecificar");

            migrationBuilder.AddColumn<string>(
                name: "tipo_paciente",
                table: "cirugias",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "SinEspecificar");
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tipo_cirugia",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "tipo_paciente",
                table: "cirugias");
        }
    }
}
