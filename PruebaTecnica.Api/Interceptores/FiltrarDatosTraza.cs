using System.Diagnostics;
using OpenTelemetry;

namespace PruebaTecnica.Api.Interceptores;

/// <summary>
/// Conserva en las trazas la plantilla de ruta y los datos operativos, nunca una URL con remesas o parámetros.
/// </summary>
internal sealed class FiltrarDatosTraza : BaseProcessor<Activity>
{
    /// <summary>Elimina las etiquetas no permitidas antes de exportar la traza.</summary>
    public override void OnEnd(Activity actividad)
    {
        foreach (var clave in actividad.TagObjects.Select(par => par.Key).ToArray())
        {
            if (clave is not ("http.route" or "http.request.method" or "http.response.status_code" or
                "network.protocol.version" or "error.type"))
                actividad.SetTag(clave, null);
        }
        actividad.DisplayName = actividad.GetTagItem("http.route")?.ToString() ?? "HTTP";
        if (actividad.StatusDescription is not null) actividad.SetStatus(actividad.Status);
    }
}
