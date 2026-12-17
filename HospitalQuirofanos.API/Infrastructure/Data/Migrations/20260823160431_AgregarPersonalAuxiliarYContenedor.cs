using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class AgregarPersonalAuxiliarYContenedor : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "circulante",
                table: "cirugias",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "contenedor_instrumental",
                table: "cirugias",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "instrumentista",
                table: "cirugias",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "circulante",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "contenedor_instrumental",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "instrumentista",
                table: "cirugias");
        }
    }
}
