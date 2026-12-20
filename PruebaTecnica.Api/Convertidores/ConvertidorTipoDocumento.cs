using System.Text.Json;
using System.Text.Json.Serialization;
using PruebaTecnica.Dominio.Enumeraciones;

namespace PruebaTecnica.Api.Convertidores;

/// <summary>Convierte el tipo de documento entre su nombre en JSON y la enumeración.</summary>
internal sealed class ConvertidorTipoDocumento : JsonConverter<TipoDocumento>
{
    // Una coincidencia por nombre evita que se combinen valores separados por comas.
    private static readonly Dictionary<string, TipoDocumento> Tipos =
        Enum.GetValues<TipoDocumento>().ToDictionary(tipo => tipo.ToString(), StringComparer.Ordinal);

    /// <summary>Lee un nombre exacto y rechaza números, combinaciones o valores desconocidos.</summary>
    public override TipoDocumento Read(ref Utf8JsonReader lector, Type tipo, JsonSerializerOptions opciones)
    {
        if (lector.TokenType == JsonTokenType.String && Tipos.TryGetValue(lector.GetString()!, out var documento))
            return documento;

        throw new JsonException();
    }

    /// <summary>Escribe el nombre del tipo de documento.</summary>
    public override void Write(Utf8JsonWriter escritor, TipoDocumento valor, JsonSerializerOptions opciones) =>
        escritor.WriteStringValue(Enum.GetName(valor) ?? throw new JsonException());
}
