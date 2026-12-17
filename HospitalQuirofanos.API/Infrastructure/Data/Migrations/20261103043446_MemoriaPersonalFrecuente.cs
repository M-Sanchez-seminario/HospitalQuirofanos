using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalQuirofanos.API.Infrastructure.Data.Migrations
{

    public partial class MemoriaPersonalFrecuente : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "nombres_personal_frecuentes",
                columns: table => new
                {
                    campo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    clave = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    nombre = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    usos = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nombres_personal_frecuentes", x => new { x.campo, x.clave });
                });
            migrationBuilder.Sql("""
                INSERT INTO nombres_personal_frecuentes (campo, clave, nombre, usos)
                SELECT campo, lower(nombre), max(nombre), count(*)
                FROM (
                    SELECT v.campo, regexp_replace(btrim(v.nombre), '\s+', ' ', 'g') AS nombre
                    FROM cirugias c
                    CROSS JOIN LATERAL (VALUES
                        ('cirujano', c.cirujano_nombre), ('anestesiologo', c.anestesiologo_nombre),
                        ('instrumentista', c.instrumentista), ('circulante', c.circulante)
                    ) AS v(campo, nombre)
                    WHERE v.nombre IS NOT NULL
                ) historial
                WHERE nombre <> '' AND lower(nombre) NOT IN ('por asignar', 'no registrado', 'sin asignar')
                GROUP BY campo, lower(nombre);

                CREATE FUNCTION recordar_personal_cirugia() RETURNS trigger AS $funcion$
                DECLARE
                    actuales jsonb;
                    anteriores jsonb;
                    campo_personal text;
                    nombre_personal text;
                    clave_personal text;
                BEGIN
                    actuales := jsonb_build_object('cirujano', NEW.cirujano_nombre,
                        'anestesiologo', NEW.anestesiologo_nombre, 'instrumentista', NEW.instrumentista, 'circulante', NEW.circulante);
                    IF TG_OP = 'UPDATE' THEN
                        anteriores := jsonb_build_object('cirujano', OLD.cirujano_nombre,
                            'anestesiologo', OLD.anestesiologo_nombre, 'instrumentista', OLD.instrumentista, 'circulante', OLD.circulante);
                    END IF;
                    FOREACH campo_personal IN ARRAY ARRAY['cirujano', 'anestesiologo', 'instrumentista', 'circulante'] LOOP
                        nombre_personal := regexp_replace(btrim(actuales ->> campo_personal), '\s+', ' ', 'g');
                        clave_personal := lower(nombre_personal);
                        IF clave_personal IS NULL OR clave_personal = '' OR clave_personal IN ('por asignar', 'no registrado', 'sin asignar') THEN
                            CONTINUE;
                        END IF;
                        IF TG_OP = 'UPDATE' AND clave_personal IS NOT DISTINCT FROM
                            lower(regexp_replace(btrim(anteriores ->> campo_personal), '\s+', ' ', 'g')) THEN
                            CONTINUE;
                        END IF;
                        INSERT INTO nombres_personal_frecuentes AS memoria (campo, clave, nombre, usos)
                        VALUES (campo_personal, clave_personal, nombre_personal, 1)
                        ON CONFLICT (campo, clave) DO UPDATE SET usos = memoria.usos + 1, nombre = EXCLUDED.nombre;
                    END LOOP;
                    RETURN NEW;
                END;
                $funcion$ LANGUAGE plpgsql;

                CREATE TRIGGER memoria_personal_cirugia
                AFTER INSERT OR UPDATE OF cirujano_nombre, anestesiologo_nombre, instrumentista, circulante ON cirugias
                FOR EACH ROW EXECUTE FUNCTION recordar_personal_cirugia();
                """);
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER IF EXISTS memoria_personal_cirugia ON cirugias;
                DROP FUNCTION IF EXISTS recordar_personal_cirugia();
                """);
            migrationBuilder.DropTable(
                name: "nombres_personal_frecuentes");
        }
    }
}
