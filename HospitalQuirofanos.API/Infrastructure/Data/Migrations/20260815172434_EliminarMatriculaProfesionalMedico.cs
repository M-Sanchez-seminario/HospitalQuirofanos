using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class EliminarMatriculaProfesionalMedico : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_medicos_matricula",
                table: "medicos");

            migrationBuilder.DropColumn(
                name: "matricula_profesional",
                table: "medicos");
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "matricula_profesional",
                table: "medicos",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ux_medicos_matricula",
                table: "medicos",
                column: "matricula_profesional",
                unique: true);
        }
    }
}
