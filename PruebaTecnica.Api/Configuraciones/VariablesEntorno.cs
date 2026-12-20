using DotNetEnv;
using Microsoft.Extensions.Configuration.Json;

namespace PruebaTecnica.Api.Configuraciones;

/// <summary>Carga de la configuración local de desarrollo.</summary>
internal static class VariablesEntorno
{
    /// <summary>
    /// Incorpora los valores no vacíos del archivo .env. Solo se aplica en Development y las variables de entorno
    /// conservan mayor prioridad.
    /// </summary>
    public static void CargarArchivoLocal(this WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment() ||
            !builder.Configuration.GetValue("Configuracion:CargarArchivoLocal", true))
            return;

        var ruta = Path.Combine(builder.Environment.ContentRootPath, ".env");
        if (!File.Exists(ruta))
            return;

        // El archivo pertenece a esta instancia. Nunca modifica Environment ni busca en carpetas superiores.
        var variables = Env.NoEnvVars().Load(ruta)
            .Where(par => !string.IsNullOrWhiteSpace(par.Value))
            .ToDictionary(par => par.Key.Replace("__", ":"), par => (string?)par.Value,
                StringComparer.OrdinalIgnoreCase);

        // Después de los valores de desarrollo y antes de secretos, entorno, argumentos y ajustes de prueba.
        var fuentes = builder.Configuration.Sources;
        var desarrollo = fuentes.OfType<JsonConfigurationSource>().FirstOrDefault(fuente =>
            string.Equals(fuente.Path, "appsettings.Development.json", StringComparison.OrdinalIgnoreCase));
        fuentes.Insert(desarrollo is null ? 0 : fuentes.IndexOf(desarrollo) + 1,
            new Microsoft.Extensions.Configuration.Memory.MemoryConfigurationSource { InitialData = variables });
    }
}
