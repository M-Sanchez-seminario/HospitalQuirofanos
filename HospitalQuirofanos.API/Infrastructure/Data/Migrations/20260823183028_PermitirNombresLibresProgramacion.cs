using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class PermitirNombresLibresProgramacion : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "paciente_id",
                table: "cirugias",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "cirujano_id",
                table: "cirugias",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "anestesiologo_nombre",
                table: "cirugias",
                type: "character varying(240)",
                maxLength: 240,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cirujano_nombre",
                table: "cirugias",
                type: "character varying(240)",
                maxLength: 240,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "paciente_nombre",
                table: "cirugias",
                type: "character varying(240)",
                maxLength: 240,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE cirugias AS c
                SET paciente_nombre = TRIM(p.nombres || ' ' || p.apellidos)
                FROM pacientes AS p
                WHERE c.paciente_id = p.id;

                UPDATE cirugias AS c
                SET cirujano_nombre = TRIM(m.nombres || ' ' || m.apellidos)
                FROM medicos AS m
                WHERE c.cirujano_id = m.id;

                UPDATE cirugias AS c
                SET anestesiologo_nombre = TRIM(m.nombres || ' ' || m.apellidos)
                FROM medicos AS m
                WHERE c.anestesiologo_id = m.id;
                """);
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "anestesiologo_nombre",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "cirujano_nombre",
                table: "cirugias");

            migrationBuilder.DropColumn(
                name: "paciente_nombre",
                table: "cirugias");

            migrationBuilder.AlterColumn<long>(
                name: "paciente_id",
                table: "cirugias",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "cirujano_id",
                table: "cirugias",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
