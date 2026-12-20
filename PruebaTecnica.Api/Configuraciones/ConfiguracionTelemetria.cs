using PruebaTecnica.Api.Excepciones;

namespace PruebaTecnica.Api.Configuraciones;

/// <summary>Opciones validadas para exportar registros y trazas a Dynatrace.</summary>
internal sealed class ConfiguracionTelemetria
{
    public required string Servicio { get; init; }
    public required Uri Logs { get; init; }
    public required Uri Trazas { get; init; }
    public required string Token { get; init; }
    public required string Esquema { get; init; }

    /// <summary>Lee la sección Telemetria.</summary>
    /// <param name="configuracion">Configuración de la aplicación.</param>
    /// <returns>Opciones de exportación, o nulo si la telemetría está desactivada.</returns>
    /// <exception cref="VariableApiNoConfigurada">Un valor falta o no es válido.</exception>
    public static ConfiguracionTelemetria? Leer(IConfiguration configuracion)
    {
        var seccion = configuracion.GetSection("Telemetria");
        if (!bool.TryParse(seccion["Activa"] ?? "false", out var activa))
            throw new VariableApiNoConfigurada("Telemetria:Activa debe ser true o false.");
        if (!activa) return null;

        var nombre = seccion["NombreServicio"];
        var token = seccion["Token"];
        var esquema = seccion["Esquema"] ?? "Bearer";
        if (esquema is not ("Bearer" or "Api-Token"))
            throw new VariableApiNoConfigurada("Telemetria:Esquema debe ser Bearer o Api-Token.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new VariableApiNoConfigurada("Falta Telemetria:NombreServicio.");
        if (string.IsNullOrWhiteSpace(token) || token.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || c == ','))
            throw new VariableApiNoConfigurada("Configure Telemetria:Token sin prefijos ni separadores.");

        return new ConfiguracionTelemetria
        {
            Servicio = nombre,
            Esquema = esquema,
            Token = token,
            Logs = LeerDestino(seccion, "EndpointLogs", "/v1/logs"),
            Trazas = LeerDestino(seccion, "EndpointTrazas", "/v1/traces")
        };
    }

    /// <summary>Lee un destino y exige una URL HTTPS con el sufijo esperado, sin credenciales ni parámetros.</summary>
    private static Uri LeerDestino(IConfiguration seccion, string clave, string sufijo)
    {
        if (!Uri.TryCreate(seccion[clave], UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length > 0 || uri.Query.Length > 0 ||
            uri.Fragment.Length > 0 || !uri.AbsolutePath.EndsWith(sufijo, StringComparison.Ordinal))
            throw new VariableApiNoConfigurada($"Telemetria:{clave} requiere una URL HTTPS terminada en {sufijo}.");
        return uri;
    }
}
