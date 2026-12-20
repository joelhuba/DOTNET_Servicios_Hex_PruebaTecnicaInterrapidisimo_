namespace PruebaTecnica.Dominio.Entidades;

/// <summary>Desglose del valor de un envío: flete, recargo por valor declarado, subtotal, IVA y total.</summary>
public sealed record Liquidacion(
    decimal Volumen,
    decimal ValorBruto,
    decimal PorcentajeRecargo,
    decimal Recargo,
    decimal Subtotal,
    decimal PorcentajeIva,
    decimal Iva,
    decimal Total);
