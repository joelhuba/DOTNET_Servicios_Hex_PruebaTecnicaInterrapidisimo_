using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.DTOs.Liquidaciones;

/// <summary>Desglose de la liquidación devuelto por la API, con importes en COP.</summary>
public sealed record LiquidacionDto(decimal Volumen, decimal ValorBruto, decimal PorcentajeRecargo,
    decimal Recargo, decimal Subtotal, decimal PorcentajeIva, decimal Iva, decimal Total)
{
    /// <summary>Crea la respuesta a partir de la liquidación del dominio.</summary>
    public static LiquidacionDto Desde(Liquidacion calculo) => new(calculo.Volumen, calculo.ValorBruto,
        calculo.PorcentajeRecargo, calculo.Recargo, calculo.Subtotal, calculo.PorcentajeIva,
        calculo.Iva, calculo.Total);
}
