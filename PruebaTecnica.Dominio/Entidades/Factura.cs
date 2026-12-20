namespace PruebaTecnica.Dominio.Entidades;

/// <summary>Factura de venta asociada a una remesa y emitida a nombre del remitente.</summary>
public sealed record Factura(
    long NumeroRemesa, DateTimeOffset FechaRegistro, Participante Titular, Liquidacion Liquidacion);
