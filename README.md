# HospitalQuirofanos

Sistema web de gestión y programación quirúrgica del Hospital de Tercer Nivel «Daniel Bracamonte», Potosí, Bolivia.

Centraliza la programación de salas, horarios, procedimientos y personal de apoyo. Incluye una pizarra quirúrgica, estadísticas de actividad y reportes PDF para consultar y compartir la programación.

## Contenido

- [Funciones principales](#funciones-principales)
- [Tecnologías](#tecnologías)
- [Arquitectura](#arquitectura)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Instalación local en Windows](#instalación-local-en-windows)
- [Cuentas y respaldo de credenciales](#cuentas-y-respaldo-de-credenciales)
- [Uso del sistema](#uso-del-sistema)
- [Base de datos](#base-de-datos)
- [Seguridad y permisos](#seguridad-y-permisos)
- [Rutas principales](#rutas-principales)
- [Compilación y mantenimiento](#compilación-y-mantenimiento)
- [Solución de problemas](#solución-de-problemas)

## Funciones principales

- Programación diaria y semanal por quirófano.
- Registro de paciente, edad en años, meses o días, modalidad de atención, diagnóstico y procedimiento.
- Asignación de cirujano, anestesiólogo, instrumentista, circulante y contenedor de instrumental.
- Comprobación de horarios y conflictos durante la programación.
- Estados de cirugía y visualización según la fecha y el horario.
- Pizarra quirúrgica para consultar la actividad de las salas.
- Estadísticas de cirugías, ocupación y tiempo programado.
- Reportes con filtros por fechas, estado, quirófano y texto de búsqueda.
- Exportación de la programación a PDF diario o por período.
- Sugerencias de nombres de personal utilizados con frecuencia.
- Acceso por roles, gestión de cuentas y cambio de contraseña.
- Interfaz adaptable con tema claro y oscuro.

## Tecnologías

| Componente | Tecnología |
| --- | --- |
| API | C# y ASP.NET Core 10 |
| Acceso a datos | Entity Framework Core 10 y Npgsql |
| Base de datos | PostgreSQL; respaldo incluido generado con PostgreSQL 18 |
| Interfaz | Vue 3.5, TypeScript 6 y Vue Router 4 |
| Herramientas del frontend | Vite 8 y npm |
| Estado compartido | Pinia 4 y composables de Vue |
| Estilos | CSS del proyecto |
| Iconos | Lucide |
| Reportes PDF | jsPDF y jsPDF-AutoTable |
| Autenticación | Cookies de ASP.NET Core y PasswordHasher de Identity |

## Arquitectura

La interfaz y la API son proyectos separados dentro del mismo repositorio. La interfaz organiza sus pantallas por módulos y consume la API mediante servicios HTTP. Los controladores validan las solicitudes y utilizan el contexto de Entity Framework Core para consultar o guardar datos en PostgreSQL.

```mermaid
flowchart LR
    Usuario["Usuario en el navegador"] --> Web["Vue y TypeScript"]
    Web -->|HTTP y JSON| API["Controladores de ASP.NET Core"]
    API --> Datos["Entity Framework Core y Npgsql"]
    Datos --> BD[(PostgreSQL)]
    Web --> PDF["Generación de PDF en el navegador"]
```

La API se organiza en cuatro partes:

| Carpeta | Responsabilidad |
| --- | --- |
| `Contracts` | Estructuras de las solicitudes y respuestas. |
| `Controllers` | Rutas HTTP, validación y operaciones del sistema. |
| `Domain` | Entidades y enumeraciones: cirugías, pacientes, usuarios, tipos y estados. |
| `Infrastructure` | Persistencia, migraciones, seguridad y configuración del servidor. |

En el frontend, cada módulo reúne sus páginas, componentes, composables y servicios. Los selectores, la configuración HTTP, el tema y las funciones compartidas se encuentran en `src/shared`.

## Estructura del proyecto

```text
HospitalQuirofanos/
├── HospitalQuirofanos.API/
│   ├── Contracts/
│   ├── Controllers/
│   ├── Domain/
│   │   ├── Entities/
│   │   └── Enums/
│   ├── Infrastructure/
│   │   ├── Data/
│   │   │   ├── Migrations/
│   │   │   ├── DevelopmentDataSeeder.cs
│   │   │   └── HospitalQuirofanosDbContext.cs
│   │   ├── Instalacion/
│   │   └── Seguridad/
│   ├── Properties/launchSettings.json
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── HospitalQuirofanos.API.csproj
│   └── Program.cs
├── HospitalQuirofanos.Web/
│   ├── public/
│   ├── src/
│   │   ├── app/
│   │   ├── assets/
│   │   ├── modules/
│   │   │   ├── agenda/
│   │   │   ├── auth/
│   │   │   ├── estadisticas/
│   │   │   ├── pizarra/
│   │   │   └── reportes/
│   │   ├── shared/
│   │   ├── styles/
│   │   ├── App.vue
│   │   └── main.ts
│   ├── .env.development
│   ├── .env.production
│   ├── package.json
│   └── vite.config.ts
├── respaldos/
│   ├── UBICACION.md
│   └── usuarios/usuarios-2026-12-15.backup
├── HospitalQuirofanos.API.slnx
├── iniciar.cmd
├── iniciar-sistema.ps1
└── README.md
```

`bin`, `obj`, `node_modules` y `dist` se generan al preparar, ejecutar o compilar los proyectos. No se incluyen en el repositorio.

## Instalación local en Windows

### Requisitos

- Git.
- .NET SDK 10.
- Node.js 24 LTS con npm.
- PostgreSQL 18. pgAdmin es opcional para administrar la base.
- PowerShell; se recomienda PowerShell 7.

Los comandos `git`, `dotnet`, `node` y `npm` deben estar disponibles en la terminal. Para utilizar las herramientas de PostgreSQL por consola, agrega su carpeta `bin` al `PATH`, normalmente `C:\Program Files\PostgreSQL\18\bin`.

### 1. Descargar el proyecto

```powershell
git clone https://github.com/M-Sanchez-seminario/HospitalQuirofanos.git
cd HospitalQuirofanos
```

### 2. Crear la base de datos

Inicia el servicio de PostgreSQL y crea una base vacía llamada `hospital_quirofanos`. Puedes hacerlo desde pgAdmin o con:

```powershell
createdb --host localhost --port 5432 --username postgres --encoding UTF8 hospital_quirofanos
```

La herramienta solicitará la contraseña del usuario de PostgreSQL cuando corresponda.

### 3. Configurar la conexión

La conexión se guarda en User Secrets de .NET, fuera de los archivos del repositorio. Sustituye `TU_CLAVE_POSTGRES` por la contraseña de tu instalación y ajusta servidor, puerto o usuario si son distintos.

```powershell
dotnet user-secrets set "ConnectionStrings:HospitalQuirofanos" "Host=localhost;Port=5432;Database=hospital_quirofanos;Username=postgres;Password=TU_CLAVE_POSTGRES" --project .\HospitalQuirofanos.API\HospitalQuirofanos.API.csproj
```

Esta configuración debe realizarse en cada equipo. Los archivos `.env` del frontend definen la dirección de la API y su tiempo de espera; la conexión a PostgreSQL corresponde a la API.

### 4. Preparar las dependencias y HTTPS

```powershell
dotnet restore .\HospitalQuirofanos.API\HospitalQuirofanos.API.csproj
dotnet dev-certs https --trust

cd .\HospitalQuirofanos.Web
npm ci
cd ..
```

Acepta la solicitud de Windows para confiar en el certificado local de desarrollo.

### 5. Preparar las tablas y las cuentas iniciales

```powershell
dotnet run --configuration Release --project .\HospitalQuirofanos.API\HospitalQuirofanos.API.csproj --launch-profile https -- --inicializar-base
```

Este comando aplica las migraciones y termina al preparar la base. Si la tabla de usuarios está vacía, crea las cuentas iniciales `admin` y `registro`. El perfil `https` establece el entorno Development, por lo que sus claves iniciales se guardan localmente en `HospitalQuirofanos.API/credenciales-iniciales.txt`.

Para conservar las cuentas del respaldo incluido, realiza la restauración indicada en la siguiente sección antes de iniciar la aplicación.

### 6. Iniciar el sistema

Desde la raíz del repositorio:

```powershell
.\iniciar.cmd
```

El iniciador valida el entorno, prepara las dependencias que falten, inicia la API y el frontend y abre el navegador.

| Servicio | Dirección local |
| --- | --- |
| Aplicación | <http://localhost:5173/login> |
| API HTTPS | <https://localhost:7053> |
| API HTTP | <http://localhost:5044> |
| Comprobación de disponibilidad | <https://localhost:7053/salud> |

La interfaz utiliza la API HTTPS. Conserva abierta la terminal del iniciador mientras trabajas; `Ctrl+C` detiene ambos servicios.

También puedes iniciarlos por separado en dos terminales:

```powershell
# Terminal 1, desde la raíz del repositorio
dotnet run --configuration Release --project .\HospitalQuirofanos.API\HospitalQuirofanos.API.csproj --launch-profile https
```

```powershell
# Terminal 2, dentro de HospitalQuirofanos.Web
npm run dev -- --host 127.0.0.1 --port 5173 --strictPort
```

El iniciador usa la configuración Debug. En esa configuración, el inicializador de desarrollo puede cargar médicos y pacientes de ejemplo si sus tablas están vacías. La configuración Release excluye ese inicializador.

## Cuentas y respaldo de credenciales

El repositorio incluye este respaldo:

[`respaldos/usuarios/usuarios-2026-12-15.backup`](respaldos/usuarios/usuarios-2026-12-15.backup)

Contiene las dos cuentas existentes al 15 de diciembre de 2026, con sus roles, estado de acceso y contraseñas guardadas como hashes. Incluye únicamente la tabla `usuarios`, su secuencia e índices. Los pacientes, las cirugías y la clave de conexión a PostgreSQL no forman parte del respaldo.

### Restaurar las cuentas en otro equipo

Primero prepara las tablas siguiendo la instalación y deja detenida la aplicación. Desde la raíz del repositorio, ejecuta:

```powershell
pg_restore --host localhost --port 5432 --username postgres --dbname hospital_quirofanos --clean --if-exists --no-owner --no-privileges --single-transaction --exit-on-error .\respaldos\usuarios\usuarios-2026-12-15.backup
```

**La restauración reemplaza las cuentas de la base de destino.** Utiliza una base nueva o conserva antes un respaldo de las cuentas que ya existan. El resto de las tablas del sistema se mantiene.

Después de restaurar, se utilizan las contraseñas vigentes cuando se creó el respaldo. Las claves nuevas que pudiera haber generado `credenciales-iniciales.txt` antes de restaurar no corresponden a esas cuentas. El archivo `.backup` conserva los hashes para autenticar a los usuarios; las contraseñas legibles no se incluyen en Git.

Si prefieres comenzar con cuentas nuevas, omite la restauración y utiliza las claves generadas durante la preparación de la base. El archivo de claves iniciales no se actualiza al cambiar una contraseña desde el sistema.

## Uso del sistema

| Rol | Acceso |
| --- | --- |
| Administrador | Estadísticas, programación, edición y eliminación de cirugías, pizarra, reportes y creación de usuarios. |
| Registro | Formulario de registro de cirugías y configuración de su propia cuenta. |

### Programar una cirugía

1. Abre **Programaciones** y selecciona **Programar cirugía**.
2. Completa los datos del paciente, edad, modalidad de atención, diagnóstico y procedimiento.
3. Indica el cirujano y, cuando corresponda, el personal de apoyo y el contenedor de instrumental.
4. Selecciona tipo de cirugía, fecha, quirófano, hora de inicio y duración estimada.
5. Pulsa **Comprobar y programar**. El sistema valida los datos y comprueba los conflictos de horario.

El personal con rol Registro utiliza la pantalla **Registro** para cargar la programación. La administración dispone del planificador diario y semanal para consultar y ajustar los registros.

### Consultar y exportar

- **Estadísticas** muestra la actividad del día y la ocupación de las salas.
- **Pizarra quirúrgica** presenta las cirugías de la fecha seleccionada y su estado.
- **Reportes** permite filtrar la programación y generar un PDF diario, de una fecha o de un período.
- **Mi cuenta** permite cambiar la contraseña. La administración también puede crear cuentas desde esa pantalla.

Los PDF se generan en el navegador y se guardan en su carpeta de descargas o en la ubicación que seleccione el usuario.

## Base de datos

| Tabla | Información |
| --- | --- |
| `cirugias` | Fecha, horario, paciente, procedimiento, personal, sala y estado. |
| `quirofanos` | Salas, sector y disponibilidad. |
| `pacientes` | Catálogo de pacientes. |
| `medicos` | Catálogo de médicos y especialidad. |
| `especialidades` | Especialidades del catálogo. |
| `usuarios` | Cuentas, roles y datos de autenticación. |
| `nombres_personal_frecuentes` | Nombres utilizados para las sugerencias de personal. |
| `__EFMigrationsHistory` | Migraciones aplicadas por Entity Framework Core. |

Las migraciones se encuentran en `HospitalQuirofanos.API/Infrastructure/Data/Migrations`. Crean y actualizan la estructura de la base; la copia de registros entre equipos se realiza mediante respaldo y restauración.

## Seguridad y permisos

- Contraseñas guardadas con `PasswordHasher` de ASP.NET Core Identity.
- Cookies de sesión `HttpOnly` y `Secure`, con una duración de hasta ocho horas.
- Verificación del usuario, rol y versión de sesión en las solicitudes autenticadas.
- Autorización por roles en los controladores de la API.
- Bloqueo temporal de quince minutos tras cinco intentos fallidos de acceso.
- Límite de solicitudes en el inicio de sesión.
- Validación de campos, longitudes, horarios y permisos en el servidor.
- Contraseñas nuevas de al menos doce caracteres.
- Conexión de base de datos configurada fuera del repositorio mediante User Secrets durante el desarrollo.

El respaldo de cuentas se incluye para trasladar los accesos a otra instalación. Contiene información de autenticación y debe mantenerse dentro del acceso autorizado al proyecto.

## Rutas principales

### Interfaz

| Ruta | Pantalla |
| --- | --- |
| `/login` | Inicio de sesión. |
| `/estadisticas` | Resumen de actividad. |
| `/programaciones` | Planificador de quirófanos. |
| `/registro` | Registro de cirugías. |
| `/pizarra` | Pizarra quirúrgica. |
| `/reportes` | Consulta y exportación de reportes. |
| `/cuenta` | Cuenta y gestión de usuarios según el rol. |

### API

| Método y ruta | Operación |
| --- | --- |
| `GET /salud` | Disponibilidad de la aplicación. |
| `POST /api/auth/login` | Iniciar sesión. |
| `GET /api/auth/sesion` | Consultar la sesión actual. |
| `POST /api/auth/logout` | Cerrar sesión. |
| `POST /api/auth/password` | Cambiar la contraseña propia. |
| `GET, POST /api/usuarios` | Listar o crear usuarios; requiere administración. |
| `GET, POST /api/cirugias` | Consultar o registrar cirugías según los permisos. |
| `GET, PUT, DELETE /api/cirugias/{id}` | Consultar, modificar o eliminar una cirugía; requiere administración. |
| `GET /api/quirofanos` | Consultar las salas. |
| `GET /api/reportes/cirugias` | Obtener registros filtrados y resumen del reporte. |
| `GET /api/personal-sugerido` | Obtener sugerencias para un campo de personal. |

En Development está disponible la descripción OpenAPI en `/openapi/v1.json`. Las solicitudes de escritura desde clientes HTTP deben incluir la cabecera `X-Hospital-Request: 1` y las operaciones protegidas requieren una sesión válida.

## Compilación y mantenimiento

Para comprobar la API:

```powershell
dotnet build .\HospitalQuirofanos.API\HospitalQuirofanos.API.csproj --configuration Release
```

Para comprobar TypeScript y compilar el frontend, desde `HospitalQuirofanos.Web`:

```powershell
npm run build
```

El resultado del frontend queda en `HospitalQuirofanos.Web/dist`. Su configuración de producción utiliza `/api`, por lo que debe servirse junto a la API o mediante un servidor que dirija esa ruta a ella. `iniciar.cmd` utiliza el servidor de desarrollo de Vite.

El respaldo de cuentas incluido es una copia de una fecha concreta. Para conservar la información clínica de una instalación, realiza un respaldo completo adicional de su base PostgreSQL con `pg_dump` o desde pgAdmin.

## Solución de problemas

| Problema | Comprobación |
| --- | --- |
| No se encuentra `dotnet`, `node` o `npm` | Revisa la instalación y el `PATH`; después abre una terminal nueva. |
| Falta `ConnectionStrings:HospitalQuirofanos` | Configura User Secrets desde el proyecto de la API, con el mismo usuario de Windows que lo ejecuta. |
| No conecta con PostgreSQL | Comprueba servicio, servidor, puerto, nombre de base, usuario y contraseña. |
| El navegador rechaza HTTPS local | Ejecuta `dotnet dev-certs https --trust` y acepta la confianza del certificado en tu equipo. |
| Los puertos están ocupados | Comprueba los puertos 5173, 7053 y 5044. Si pertenecen a una ejecución anterior del proyecto, usa `.\iniciar.cmd -Reiniciar`. |
| Quieres revisar el entorno antes de iniciar | Ejecuta `.\iniciar.cmd -SoloValidar`. |
| Las claves iniciales no permiten entrar | Comprueba si se restauraron las cuentas del respaldo o si la contraseña ya fue cambiada. |
| La cuenta está temporalmente bloqueada | Espera quince minutos y verifica las credenciales antes de volver a intentar el acceso. |
| Aparecen `bin`, `obj` o cachés después de limpiar | Son archivos generados normalmente al ejecutar o compilar el proyecto. |
