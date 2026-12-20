using PruebaTecnica.Aplicacion.DTOs.Envios;
using PruebaTecnica.Aplicacion.DTOs.Liquidaciones;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.DTOs.Facturas;

/// <summary>Factura devuelta por la API.</summary>
public sealed record FacturaRespuesta(long NumeroRemesa, DateTimeOffset FechaRegistro,
    ParticipanteDto Titular, LiquidacionDto Liquidacion)
{
    /// <summary>Crea la respuesta a partir de la factura del dominio.</summary>
    public static FacturaRespuesta Desde(Factura factura) => new(factura.NumeroRemesa, factura.FechaRegistro,
        ParticipanteDto.Desde(factura.Titular), LiquidacionDto.Desde(factura.Liquidacion));
}
