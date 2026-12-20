using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using PruebaTecnica.Api.Constantes;
using PruebaTecnica.Api.Extensiones;
using PruebaTecnica.Aplicacion.Excepciones;
using PruebaTecnica.Dominio.Excepciones;

namespace PruebaTecnica.Api.Interceptores;

/// <summary>Convierte las excepciones no controladas en respuestas HTTP con un formato uniforme.</summary>
public sealed class ManejadorErrores(ILogger<ManejadorErrores> registro) : IExceptionHandler
{
    /// <summary>
    /// Asigna a cada excepción su estado HTTP. Los errores internos se registran y se responden sin exponer
    /// detalles.
    /// </summary>
    /// <param name="contexto">Petición en curso.</param>
    /// <param name="error">Excepción producida.</param>
    /// <param name="cancelacion">Token para cancelar la operación.</param>
    /// <returns>Siempre verdadero, porque la respuesta ya fue escrita.</returns>
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception error, CancellationToken cancelacion)
    {
        var (estado, titulo) = error switch
        {
            ValidationException => (400, MensajesError.SolicitudInvalida),
            CredencialesInvalidasExcepcion => (401, MensajesError.CredencialesInvalidas),
            RemesaNoEncontradaExcepcion => (404, MensajesError.RemesaNoEncontrada),
            TarifaModificadaExcepcion => (409, MensajesError.TarifaModificada),
            ExcepcionDominio => (422, MensajesError.EnvioRechazado),
            _ => (500, MensajesError.ErrorInterno)
        };

        var datos = new Dictionary<string, object?> { ["traceId"] = contexto.TraceIdentifier };
        var detalle = error.Message;
        if (error is ValidationException validacion)
        {
            detalle = MensajesError.RevisarCampos;
            datos["errors"] = validacion.Errors.GroupBy(e => ValidacionExtensiones.RutaJson(e.PropertyName))
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        }
        if (error is TarifaModificadaExcepcion tarifa)
            datos["totalActual"] = tarifa.TotalActual;
        if (estado == 500)
        {
            registro.LogError(error, "Error en la operación {TraceId}", contexto.TraceIdentifier);
            detalle = "No fue posible completar la operación.";
        }
        if (estado == 401)
            contexto.Response.Headers.WWWAuthenticate = "Bearer";

        await Results.Problem(statusCode: estado, title: titulo, detail: detalle,
            instance: contexto.Request.Path, extensions: datos).ExecuteAsync(contexto);
        return true;
    }
}
