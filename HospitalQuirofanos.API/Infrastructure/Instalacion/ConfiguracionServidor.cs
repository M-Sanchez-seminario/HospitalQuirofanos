using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace HospitalQuirofanos.API.Infrastructure.Instalacion;

public static class ConfiguracionServidor
{
    private sealed record Secretos(string ConexionProtegida);

    public static void CargarSecretos(ConfigurationManager configuracion)
    {
        var archivo = configuracion["Instalacion:ArchivoSecretos"];
        if (string.IsNullOrWhiteSpace(archivo)) return;
        if (!OperatingSystem.IsWindows()) throw new InvalidOperationException("La configuración instalada requiere Windows.");
        var secretos = JsonSerializer.Deserialize<Secretos>(File.ReadAllText(archivo))
            ?? throw new InvalidOperationException("No se pudo leer la configuración protegida del servidor.");
        var bytes = ProtectedData.Unprotect(Convert.FromBase64String(secretos.ConexionProtegida), null, DataProtectionScope.LocalMachine);
        try
        {
            configuracion.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:HospitalQuirofanos"] = Encoding.UTF8.GetString(bytes)
            });
        }
        finally { CryptographicOperations.ZeroMemory(bytes); }
    }

    public static void ConfigurarClaves(IServiceCollection servicios, IConfiguration configuracion)
    {
        var carpeta = configuracion["Instalacion:CarpetaClaves"];
        if (string.IsNullOrWhiteSpace(carpeta)) return;
        if (!OperatingSystem.IsWindows()) throw new InvalidOperationException("La protección de claves instalada requiere Windows.");
        servicios.AddDataProtection().SetApplicationName("HospitalQuirofanos")
            .PersistKeysToFileSystem(new DirectoryInfo(carpeta))
            .ProtectKeysWithDpapi(protectToLocalMachine: true);
    }

    public static X509Certificate2? ConfigurarHttps(IWebHostBuilder host, IConfiguration configuracion)
    {
        var huella = configuracion["Instalacion:CertificadoHuella"];
        if (string.IsNullOrWhiteSpace(huella)) return null;
        if (!OperatingSystem.IsWindows()) throw new InvalidOperationException("El certificado instalado requiere Windows.");
        var puerto = configuracion.GetValue<int>("Instalacion:PuertoHttps");
        if (puerto is < 1 or > 65535) throw new InvalidOperationException("El puerto HTTPS no es válido.");
        using var almacen = new X509Store(StoreName.My, StoreLocation.LocalMachine);
        almacen.Open(OpenFlags.ReadOnly);
        var encontrados = almacen.Certificates.Find(X509FindType.FindByThumbprint, huella, validOnly: false);
        if (encontrados.Count != 1 || !encontrados[0].HasPrivateKey || encontrados[0].NotAfter.ToUniversalTime() <= DateTime.UtcNow)
            throw new InvalidOperationException("El certificado HTTPS del servidor no está disponible o ha vencido.");
        var certificado = encontrados[0];
        host.ConfigureKestrel(servidor => servidor.ListenAnyIP(puerto, endpoint => endpoint.UseHttps(certificado)));
        return certificado;
    }
}
