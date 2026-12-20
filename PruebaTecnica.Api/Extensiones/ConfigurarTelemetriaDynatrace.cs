using System.Diagnostics;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Api.Interceptores;

namespace PruebaTecnica.Api.Extensiones;

/// <summary>Configuración de OpenTelemetry para enviar datos a Dynatrace.</summary>
internal static class ConfigurarTelemetriaDynatrace
{
    private const string Categoria = "Logistica.Peticiones";

    /// <summary>Registra la exportación de trazas y del resumen de peticiones por OTLP.</summary>
    public static void AgregarTelemetria(this WebApplicationBuilder builder, ConfiguracionTelemetria config)
    {
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(recurso => recurso.AddService(config.Servicio))
            .WithTracing(trazas => trazas
                .AddAspNetCoreInstrumentation(opciones =>
                    opciones.Filter = contexto => contexto.Request.Path.StartsWithSegments("/api/v1"))
                .AddHttpClientInstrumentation()
                .AddProcessor(new FiltrarDatosTraza())
                .AddOtlpExporter("trazas", opciones => ConfigurarExportador(opciones, config.Trazas, config)));

        // Los errores completos de EF y del servidor permanecen en los proveedores locales.
        builder.Logging.AddFilter<OpenTelemetryLoggerProvider>((categoria, nivel) =>
            categoria == Categoria && nivel >= LogLevel.Information);
        builder.Logging.AddOpenTelemetry(logs =>
        {
            logs.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(config.Servicio));
            logs.IncludeScopes = false;
            logs.IncludeFormattedMessage = true;
            logs.AddOtlpExporter("logs", opciones => ConfigurarExportador(opciones, config.Logs, config));
        });
    }

    /// <summary>Define el destino, el protocolo y la autenticación de un exportador.</summary>
    private static void ConfigurarExportador(OtlpExporterOptions opciones, Uri destino, ConfiguracionTelemetria config)
    {
        opciones.Endpoint = destino;
        opciones.Protocol = OtlpExportProtocol.HttpProtobuf;
        opciones.Headers = $"Authorization={config.Esquema} {config.Token}";
    }

    /// <summary>Registra la plantilla de ruta, el estado y la duración de cada petición a la API.</summary>
    public static void UsarRegistroPeticiones(this WebApplication app)
    {
        var registro = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger(Categoria);
        app.Use(async (contexto, siguiente) =>
        {
            var inicio = Stopwatch.GetTimestamp();
            await siguiente(contexto);
            if (contexto.Request.Path.StartsWithSegments("/api/v1") &&
                contexto.GetEndpoint() is RouteEndpoint ruta)
            {
                registro.LogInformation("Ruta {Ruta}, estado {Estado}, duración {DuracionMs} ms",
                    ruta.RoutePattern.RawText, contexto.Response.StatusCode,
                    Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            }
        });
    }
}
