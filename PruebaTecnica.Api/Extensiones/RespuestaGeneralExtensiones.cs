using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Extensiones;

/// <summary>Adaptación de los errores al formato común de la API.</summary>
internal static class RespuestaGeneralExtensiones
{
    /// <summary>
    /// Agrega los campos de la respuesta común sin alterar la raíz de ProblemDetails. Se aplica por igual a los
    /// errores de MVC, excepciones, JWT y rutas.
    /// </summary>
    public static void IncluirRespuestaGeneral(this ProblemDetails problema)
    {
        problema.Extensions.TryGetValue("errors", out var errores);
        var campos = problema is HttpValidationProblemDetails validacion
            ? validacion.Errors
            : errores as IDictionary<string, string[]>;

        var mensaje = problema.Detail ?? problema.Title ?? "No fue posible completar la operación.";
        var respuesta = RespuestaGeneral<object?>.Fail(mensaje, campos?.Values.SelectMany(mensajes => mensajes));

        problema.Extensions["operacionExitosa"] = respuesta.OperacionExitosa;
        problema.Extensions["mensaje"] = respuesta.Mensaje;
        problema.Extensions["errores"] = respuesta.Errores;
        problema.Extensions["resultado"] = respuesta.Resultado;
    }
}
