using System.Text.Json;
using PruebaTecnica.Api.Constantes;

namespace PruebaTecnica.Api.Extensiones;

/// <summary>Normalización de los errores de validación que recibe el front.</summary>
internal static class ValidacionExtensiones
{
    /// <summary>
    /// Convierte la ruta de una propiedad al nombre usado en JSON, por ejemplo Paquete.Peso en paquete.peso.
    /// </summary>
    public static string RutaJson(string ruta)
    {
        if (ruta is "" or "$" or "solicitud")
            return "cuerpo";

        if (ruta.StartsWith("$.", StringComparison.Ordinal))
            ruta = ruta[2..];

        return string.Join('.', ruta.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
    }

    /// <summary>Reemplaza los mensajes técnicos de lectura del JSON por mensajes en español para cada campo.</summary>
    public static void NormalizarErroresDeEntrada(this HttpValidationProblemDetails problema)
    {
        problema.Title = MensajesError.SolicitudInvalida;
        problema.Detail = MensajesError.RevisarCampos;
        var errores = new Dictionary<string, string[]>();
        foreach (var clave in problema.Errors.Keys)
        {
            // MVC añade el parámetro de la acción cuando falla la lectura de un campo JSON.
            if (clave == "solicitud" && problema.Errors.Count > 1)
                continue;

            var ruta = RutaJson(clave);
            var campo = ruta[(ruta.LastIndexOf('.') + 1)..];
            errores[ruta] = [ruta == "cuerpo" || clave.StartsWith('$')
                ? MensajeDeFormato(campo)
                : $"El campo {campo} es obligatorio."];
        }
        problema.Errors = errores;
    }

    /// <summary>Devuelve el mensaje que explica el formato esperado de un campo.</summary>
    public static string MensajeDeFormato(string campo) => campo switch
    {
        "cuerpo" => "Envíe el cuerpo de la solicitud en formato JSON válido.",
        "tipoDocumento" => "Seleccione un solo tipo de documento entre CC, CE, NIT y Pasaporte.",
        "peso" => "El peso debe ser un número.",
        "largo" or "ancho" or "alto" => $"El {campo} debe ser un número.",
        "valorDeclarado" => "El valor declarado debe ser un número.",
        "totalEsperado" => "El total esperado debe ser un número.",
        "idCiudad" => "El identificador de la ciudad debe ser un número entero.",
        "usuario" => "El usuario debe ser texto.",
        "contrasena" => "La contraseña debe ser texto.",
        "telefono" => "Envíe el teléfono como texto con dígitos sin espacios.",
        "numeroDocumento" => "Envíe el número de documento como texto.",
        "primerNombre" or "segundoNombre" or "primerApellido" or "segundoApellido" or "direccion" =>
            "El campo debe contener texto.",
        _ => "Revise el nombre y el formato del campo."
    };
}
