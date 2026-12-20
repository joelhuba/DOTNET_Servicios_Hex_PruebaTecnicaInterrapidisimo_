using PruebaTecnica.Aplicacion.Envoltorios;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;

namespace PruebaTecnica.Api.Extensiones;

/// <summary>Sondas que utilizan el balanceador y Kubernetes para comprobar el estado del pod.</summary>
internal static class SondasExtensiones
{
    /// <summary>Publica /estado/vivo, que confirma el proceso, y /estado/listo, que además comprueba MySQL.</summary>
    public static void MapearSondas(this WebApplication app)
    {
        // El Ingress solo publica /api/v1. El balanceador y Kubernetes consultan el pod directamente.
        var estado = app.MapGroup("/estado").AllowAnonymous().ExcludeFromDescription();
        estado.MapGet("/vivo", () => RespuestaGeneral<string>.Ok("Activo", "Proceso disponible."));
        estado.MapGet("/listo", ComprobarConexionAsync);
    }

    /// <summary>Responde 200 si hay conexión con la base de datos y 503 si no la hay.</summary>
    private static async Task<IResult> ComprobarConexionAsync(LogisticaContexto contexto, CancellationToken cancelacion)
    {
        if (await contexto.Database.CanConnectAsync(cancelacion))
            return Results.Ok(RespuestaGeneral<string>.Ok("Listo", "Servicio disponible."));

        return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "Servicio temporalmente no disponible");
    }
}
