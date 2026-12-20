using System.Text.Json.Serialization;

namespace PruebaTecnica.Aplicacion.Envoltorios;

/// <summary>Formato común de las respuestas de la API.</summary>
public sealed class RespuestaGeneral<T>
{
    /// <summary>Se crea únicamente mediante Ok o Fail para mantener un estado coherente.</summary>
    private RespuestaGeneral(bool operacionExitosa, string mensaje, IReadOnlyList<string> errores, T? resultado)
    {
        OperacionExitosa = operacionExitosa;
        Mensaje = mensaje;
        Errores = errores;
        Resultado = resultado;
    }

    [JsonPropertyName("operacionExitosa")]
    public bool OperacionExitosa { get; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; }

    [JsonPropertyName("errores")]
    public IReadOnlyList<string> Errores { get; }

    [JsonPropertyName("resultado")]
    public T? Resultado { get; }

    /// <summary>Crea una respuesta exitosa con su resultado.</summary>
    public static RespuestaGeneral<T> Ok(T datos, string mensaje) =>
        new(true, mensaje, [], datos);

    /// <summary>Crea una respuesta fallida. Si no recibe errores, usa el mensaje como único error.</summary>
    public static RespuestaGeneral<T> Fail(string mensaje, IEnumerable<string>? errores = null)
    {
        var lista = errores?.Distinct().ToArray();
        return new(false, mensaje, lista is { Length: > 0 } ? lista : [mensaje], default);
    }
}
