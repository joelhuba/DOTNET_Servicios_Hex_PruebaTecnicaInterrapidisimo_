using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.Enumeraciones;
using PruebaTecnica.Aplicacion.DTOs.Liquidaciones;

namespace PruebaTecnica.Aplicacion.DTOs.Envios;

/// <summary>Datos de un participante devueltos por la API, con el nombre de su ciudad.</summary>
public sealed record ParticipanteDto(
    TipoDocumento TipoDocumento, string NumeroDocumento, string PrimerNombre, string? SegundoNombre,
    string PrimerApellido, string? SegundoApellido, int IdCiudad, string Ciudad, string Direccion, string Telefono)
{
    /// <summary>Crea la respuesta a partir del participante del dominio.</summary>
    public static ParticipanteDto Desde(Participante persona) => new(
        persona.Documento.Tipo, persona.Documento.Numero, persona.PrimerNombre, persona.SegundoNombre,
        persona.PrimerApellido, persona.SegundoApellido, persona.IdCiudad, persona.Ciudad,
        persona.Direccion, persona.Telefono);
}

/// <summary>Envío registrado, con sus participantes, paquete y liquidación.</summary>
public sealed record EnvioRespuesta(long NumeroRemesa, DateTimeOffset FechaRegistro, ParticipanteDto Remitente,
    ParticipanteDto Destinatario, PaqueteSolicitud Paquete, LiquidacionDto Liquidacion)
{
    /// <summary>Crea la respuesta a partir del envío del dominio.</summary>
    public static EnvioRespuesta Desde(Envio envio) => new(
        envio.NumeroRemesa, envio.FechaRegistro,
        ParticipanteDto.Desde(envio.Remitente), ParticipanteDto.Desde(envio.Destinatario),
        new PaqueteSolicitud(envio.Dimensiones.Largo, envio.Dimensiones.Ancho, envio.Dimensiones.Alto,
            envio.Peso, envio.ValorDeclarado), LiquidacionDto.Desde(envio.Liquidacion));
}
