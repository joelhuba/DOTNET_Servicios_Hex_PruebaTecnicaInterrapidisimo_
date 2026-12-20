using System.Text.Json.Serialization;
using PruebaTecnica.Dominio.Enumeraciones;

namespace PruebaTecnica.Aplicacion.DTOs.Envios;

/// <summary>Datos del remitente o del destinatario recibidos por la API.</summary>
public sealed record ParticipanteSolicitud(
    [property: JsonRequired] TipoDocumento TipoDocumento,
    string NumeroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    int IdCiudad,
    string Direccion,
    string Telefono);

/// <summary>Datos del paquete: medidas en metros, peso en kilogramos y valor declarado en COP.</summary>
public sealed record PaqueteSolicitud(
    decimal Largo,
    decimal Ancho,
    decimal Alto,
    decimal Peso,
    decimal ValorDeclarado);

/// <summary>Datos para registrar una venta. El total esperado es el que vio el operador al cotizar.</summary>
public sealed record RegistrarEnvioSolicitud(
    ParticipanteSolicitud Remitente,
    ParticipanteSolicitud Destinatario,
    PaqueteSolicitud Paquete,
    decimal? TotalEsperado = null);
