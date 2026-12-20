using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Aplicacion.DTOs.Parametros;

/// <summary>Porcentaje de recargo aplicable hasta un valor declarado, inclusive.</summary>
public sealed record RangoDto(decimal Hasta, decimal Porcentaje);

/// <summary>Parámetros tarifarios que usa el front para estimar el valor del envío.</summary>
public sealed record ParametrosDto(decimal TarifaBase, decimal PesoBase, decimal ValorKiloAdicional,
    decimal ValorDeclaradoMaximo, decimal VolumenMaximo, decimal PorcentajeIva, IReadOnlyList<RangoDto> Rangos)
{
    /// <summary>Crea la respuesta con los rangos ya validados y ajustados al máximo permitido.</summary>
    public static ParametrosDto Desde(ConfiguracionTarifaria valores) => new(valores.TarifaBase, valores.PesoBase,
        valores.ValorKiloAdicional, valores.ValorDeclaradoMaximo, valores.VolumenMaximo, valores.PorcentajeIva,
        valores.ObtenerRangosVigentes().Select(r => new RangoDto(r.Hasta, r.Porcentaje)).ToList());
}
