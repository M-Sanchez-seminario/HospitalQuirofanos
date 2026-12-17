[CmdletBinding()]
param(
    [switch]$SoloValidar,
    [switch]$NoAbrirNavegador,
    [switch]$Reiniciar
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$raiz = $PSScriptRoot
$proyectoApi = Join-Path $raiz "HospitalQuirofanos.API\HospitalQuirofanos.API.csproj"
$directorioWeb = Join-Path $raiz "HospitalQuirofanos.Web"
$entradaVite = Join-Path $directorioWeb "node_modules\vite\bin\vite.js"
$urlWeb = "http://localhost:5173"
$puertosRequeridos = @(5044, 7053, 5173)
$procesos = [System.Collections.Generic.List[System.Diagnostics.Process]]::new()

function Escribir-Paso {
    param([string]$Mensaje)

    Write-Host "`n==> $Mensaje" -ForegroundColor Cyan
}

function Obtener-Comando {
    param([string]$Nombre)

    $comando = Get-Command $Nombre -ErrorAction SilentlyContinue
    if ($null -eq $comando) {
        throw "No se encontro '$Nombre' en el PATH. Instalalo antes de iniciar el sistema."
    }

    return $comando.Source
}

function Probar-PuertoLibre {
    param([int]$Puerto)

    $conexion = Get-NetTCPConnection -State Listen -LocalPort $Puerto -ErrorAction SilentlyContinue
    return $null -eq $conexion
}

function Obtener-ServicioProyecto {
    param([int]$Puerto, [ValidateSet("API", "Frontend")][string]$Tipo)

    $conexiones = @(Get-NetTCPConnection -State Listen -LocalPort $Puerto -ErrorAction SilentlyContinue)
    if ($conexiones.Count -eq 0) { return $null }
    $identificadores = @($conexiones | Select-Object -ExpandProperty OwningProcess -Unique)
    if ($identificadores.Count -ne 1) {
        throw "El puerto $Puerto tiene varios procesos escuchando. No se modifico ninguno."
    }
    $identificador = [int]$identificadores[0]
    $informacion = Get-CimInstance Win32_Process -Filter "ProcessId = $identificador" -ErrorAction SilentlyContinue
    if ($null -eq $informacion) {
        throw "No se pudo identificar el proceso del puerto $Puerto. No se modifico ninguno."
    }
    $esDelProyecto = $false
    if ($Tipo -eq "API") {
        $carpetaBinApi = Join-Path $raiz "HospitalQuirofanos.API\bin\"
        $ejecutable = [string]$informacion.ExecutablePath
        $esDelProyecto = $informacion.Name -eq "HospitalQuirofanos.API.exe" -and
            $ejecutable.StartsWith($carpetaBinApi, [StringComparison]::OrdinalIgnoreCase)
    }
    else {
        $linea = [string]$informacion.CommandLine
        $esDelProyecto = $informacion.Name -eq "node.exe" -and
            $linea.IndexOf($entradaVite, [StringComparison]::OrdinalIgnoreCase) -ge 0
    }
    if (-not $esDelProyecto) {
        throw "El puerto $Puerto lo usa '$($informacion.Name)' (PID $identificador), ajeno a este proyecto. No se cerro."
    }
    return Get-Process -Id $identificador -ErrorAction Stop
}

function Detener-InstanciaExistente {
    param([System.Diagnostics.Process[]]$Servicios)
    foreach ($servicio in @($Servicios | Where-Object { $null -ne $_ } | Sort-Object Id -Unique)) {
        try {
            if (-not $servicio.HasExited) {
                Write-Host "    Cerrando instancia del proyecto: $($servicio.ProcessName) (PID $($servicio.Id))." -ForegroundColor Yellow
                $servicio.Kill()
                if (-not $servicio.WaitForExit(10000)) {
                    throw "El proceso $($servicio.Id) no se cerro a tiempo."
                }
            }
        }
        catch [System.InvalidOperationException] {
        }
    }
    $limite = [DateTime]::UtcNow.AddSeconds(10)
    do {
        $ocupados = @($puertosRequeridos | Where-Object { -not (Probar-PuertoLibre -Puerto $_) })
        if ($ocupados.Count -eq 0) { return }
        Start-Sleep -Milliseconds 300
    } while ([DateTime]::UtcNow -lt $limite)
    throw "Los puertos no se liberaron a tiempo. Vuelve a intentar el inicio."
}
function Probar-ConexionConfigurada {
    param([string]$Dotnet)

    if (-not [string]::IsNullOrWhiteSpace($env:ConnectionStrings__HospitalQuirofanos)) {
        return $true
    }

    $salida = & $Dotnet user-secrets list --project $proyectoApi 2>$null
    return [bool]($salida | Where-Object {
        $_ -match '^ConnectionStrings:HospitalQuirofanos\s*='
    })
}

function Convertir-ArgumentoProceso {
    param([string]$Valor)

    return '"' + ($Valor -replace '"', '\"') + '"'
}

function Iniciar-ProcesoAdministrado {
    param(
        [string]$Nombre,
        [string]$Ejecutable,
        [string[]]$Argumentos,
        [string]$DirectorioTrabajo
    )

    $inicio = [System.Diagnostics.ProcessStartInfo]::new()
    $inicio.FileName = $Ejecutable
    $inicio.Arguments = ($Argumentos | ForEach-Object {
        Convertir-ArgumentoProceso $_
    }) -join ' '
    $inicio.WorkingDirectory = $DirectorioTrabajo
    $inicio.UseShellExecute = $false
    $inicio.CreateNoWindow = $true

    $proceso = [System.Diagnostics.Process]::new()
    $proceso.StartInfo = $inicio

    if (-not $proceso.Start()) {
        throw "No se pudo iniciar $Nombre."
    }

    $procesos.Add($proceso)
    Write-Host "    $Nombre iniciado (PID $($proceso.Id))." -ForegroundColor Green
    return $proceso
}

function Esperar-Puerto {
    param(
        [int]$Puerto,
        [System.Diagnostics.Process]$Proceso,
        [string]$Nombre,
        [int]$Segundos = 60
    )

    $limite = [DateTime]::UtcNow.AddSeconds($Segundos)
    while ([DateTime]::UtcNow -lt $limite) {
        if ($Proceso.HasExited) {
            throw "$Nombre finalizo durante el arranque con codigo $($Proceso.ExitCode)."
        }

        if (-not (Probar-PuertoLibre -Puerto $Puerto)) {
            return
        }

        Start-Sleep -Milliseconds 300
    }

    throw "$Nombre no abrio el puerto $Puerto dentro de $Segundos segundos."
}

function Detener-Procesos {
    foreach ($proceso in $procesos) {
        if ($null -eq $proceso) {
            continue
        }

        try {
            if (-not $proceso.HasExited) {
                & taskkill.exe /PID $proceso.Id /T /F 2>$null | Out-Null
            }
        }
        catch {
            Write-Warning "No se pudo detener el proceso $($proceso.Id): $($_.Exception.Message)"
        }
        finally {
            $proceso.Dispose()
        }
    }
}

try {
    Escribir-Paso "Validando el entorno"

    $dotnet = Obtener-Comando "dotnet"
    $node = Obtener-Comando "node"
    [void](Obtener-Comando "npm.cmd")

    if (-not (Test-Path -LiteralPath $proyectoApi -PathType Leaf)) {
        throw "No se encontro el proyecto de la API: $proyectoApi"
    }

    if (-not (Test-Path -LiteralPath (Join-Path $directorioWeb "package.json") -PathType Leaf)) {
        throw "No se encontro el package.json del frontend."
    }

    if (-not (Probar-ConexionConfigurada -Dotnet $dotnet)) {
        throw @"
No esta configurada ConnectionStrings:HospitalQuirofanos.
Configurala con:
dotnet user-secrets set "ConnectionStrings:HospitalQuirofanos" "Host=localhost;Port=5432;Database=hospital_quirofanos;Username=...;Password=..." --project "$proyectoApi"
"@
    }

    $apiExistente = Obtener-ServicioProyecto -Puerto 7053 -Tipo API
    $apiHttpExistente = Obtener-ServicioProyecto -Puerto 5044 -Tipo API
    $webExistente = Obtener-ServicioProyecto -Puerto 5173 -Tipo Frontend
    if ($apiExistente -and $apiHttpExistente -and $apiExistente.Id -ne $apiHttpExistente.Id) {
        throw "Los puertos de la API pertenecen a instancias distintas del proyecto. Cierra esas instancias antes de continuar."
    }

    if ($SoloValidar) {
        if ($apiExistente -or $apiHttpExistente -or $webExistente) {
            Write-Host "    Se detectaron servicios de este proyecto ya iniciados; no se cerraran." -ForegroundColor Green
        }
    }
    elseif ($Reiniciar) {
        Escribir-Paso "Reiniciando los servicios de este proyecto"
        Detener-InstanciaExistente -Servicios @($apiExistente, $apiHttpExistente, $webExistente)
    }
    elseif ($apiExistente -and $apiHttpExistente -and $webExistente) {
        Write-Host "`nEl sistema ya esta iniciado en $urlWeb/login" -ForegroundColor Green
        Write-Host "No se inicio otra copia. Para recompilar y reiniciar: .\iniciar-sistema.ps1 -Reiniciar" -ForegroundColor Cyan
        if (-not $NoAbrirNavegador) { Start-Process "$urlWeb/login" }
        exit 0
    }
    elseif ($apiExistente -or $apiHttpExistente -or $webExistente) {
        throw "Hay una instancia incompleta de este proyecto. Para iniciar ambos servicios ejecuta: .\iniciar-sistema.ps1 -Reiniciar"
    }

    $serviciosPostgres = Get-Service -ErrorAction SilentlyContinue | Where-Object {
        $_.Name -match 'postgres' -or $_.DisplayName -match 'postgres'
    }
    if ($serviciosPostgres -and -not ($serviciosPostgres | Where-Object Status -eq 'Running')) {
        Write-Warning "PostgreSQL esta instalado localmente, pero su servicio no esta iniciado."
    }

    & $dotnet dev-certs https --check 2>$null | Out-Null
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "El certificado HTTPS de desarrollo no esta listo. Ejecuta: dotnet dev-certs https --trust"
    }

    Write-Host "    Entorno listo: .NET, Node, conexion y puertos." -ForegroundColor Green

    if ($SoloValidar) {
        Write-Host "`nValidacion completada. No se inicio ningun servicio." -ForegroundColor Green
        exit 0
    }

    if (-not (Test-Path -LiteralPath (Join-Path $raiz "HospitalQuirofanos.API\obj\project.assets.json"))) {
        Escribir-Paso "Restaurando dependencias de la API"
        & $dotnet restore $proyectoApi
        if ($LASTEXITCODE -ne 0) {
            throw "Fallo la restauracion de dependencias de la API."
        }
    }

    if (-not (Test-Path -LiteralPath $entradaVite -PathType Leaf)) {
        Escribir-Paso "Instalando dependencias del frontend"
        Push-Location $directorioWeb
        try {
            & npm.cmd ci
            if ($LASTEXITCODE -ne 0) {
                throw "Fallo la instalacion de dependencias del frontend."
            }
        }
        finally {
            Pop-Location
        }
    }

    Escribir-Paso "Iniciando API y frontend"

    $api = Iniciar-ProcesoAdministrado `
        -Nombre "API" `
        -Ejecutable $dotnet `
        -Argumentos @("run", "--project", $proyectoApi, "--launch-profile", "https") `
        -DirectorioTrabajo $raiz

    $web = Iniciar-ProcesoAdministrado `
        -Nombre "Frontend" `
        -Ejecutable $node `
        -Argumentos @($entradaVite, "--host", "127.0.0.1", "--port", "5173", "--strictPort") `
        -DirectorioTrabajo $directorioWeb

    Esperar-Puerto -Puerto 7053 -Proceso $api -Nombre "La API"
    Esperar-Puerto -Puerto 5173 -Proceso $web -Nombre "El frontend"

    Write-Host "`nSistema disponible en $urlWeb" -ForegroundColor Green
    Write-Host "Presiona Ctrl+C para cerrar la API y el frontend." -ForegroundColor Yellow

    if (-not $NoAbrirNavegador) {
        Start-Process "$urlWeb/login"
    }

    while (-not $api.HasExited -and -not $web.HasExited) {
        Start-Sleep -Milliseconds 500
    }

    if ($api.HasExited) {
        throw "La API se detuvo con codigo $($api.ExitCode)."
    }

    throw "El frontend se detuvo con codigo $($web.ExitCode)."
}
catch {
    Write-Host "`nERROR: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
finally {
    Detener-Procesos
}
