using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.Excepciones;

namespace PruebaTecnica.Dominio.ObjetosDeValor;

/// <summary>Parámetros vigentes para liquidar un envío, consultados desde la base de datos.</summary>
public sealed record ConfiguracionTarifaria(
    decimal TarifaBase,
    decimal PesoBase,
    decimal ValorKiloAdicional,
    decimal ValorDeclaradoMaximo,
    decimal VolumenMaximo,
    decimal PorcentajeIva,
    IReadOnlyList<RangoValorDeclarado> Rangos)
{
    /// <summary>
    /// Valida la configuración y devuelve los rangos ordenados, ajustando el último al valor declarado máximo.
    /// </summary>
    /// <returns>Rangos aplicables, de menor a mayor límite.</returns>
    /// <exception cref="ConfiguracionTarifariaInvalidaExcepcion">Algún parámetro o rango no es válido.</exception>
    public IReadOnlyList<RangoValorDeclarado> ObtenerRangosVigentes()
    {
        if (TarifaBase <= 0 || PesoBase <= 0 || ValorKiloAdicional < 0 ||
            ValorDeclaradoMaximo <= 0 || VolumenMaximo <= 0 || PorcentajeIva is < 0 or > 100)
        {
            throw new ConfiguracionTarifariaInvalidaExcepcion("Los parámetros de liquidación no son válidos.");
        }

        if (Rangos is not { Count: > 0 } ||
            Rangos.Any(r => r is null || r.Hasta <= 0 || r.Porcentaje is < 0 or > 100) ||
            Rangos.DistinctBy(r => r.Hasta).Count() != Rangos.Count)
        {
            throw new ConfiguracionTarifariaInvalidaExcepcion(
                "Se requiere al menos un rango, con límites positivos y únicos y porcentajes entre 0 y 100.");
        }

        var vigentes = new List<RangoValorDeclarado>(Rangos.Count);
        foreach (var rango in Rangos.OrderBy(r => r.Hasta))
        {
            vigentes.Add(rango);
            if (rango.Hasta >= ValorDeclaradoMaximo)
                break;
        }

        // El máximo recorta o extiende el último tramo vigente sin modificar el catálogo.
        vigentes[^1] = vigentes[^1] with { Hasta = ValorDeclaradoMaximo };
        return vigentes;
    }

    /// <summary>Obtiene el porcentaje de recargo del rango que corresponde al valor declarado.</summary>
    /// <param name="valorDeclarado">Valor declarado del paquete en COP.</param>
    /// <returns>Porcentaje de recargo, por ejemplo 1,5 para el 1,5 %.</returns>
    /// <exception cref="ValorDeclaradoExcedidoExcepcion">El valor declarado supera el máximo permitido.</exception>
    internal decimal ObtenerPorcentajeRecargo(decimal valorDeclarado)
    {
        var vigentes = ObtenerRangosVigentes();
        if (valorDeclarado > ValorDeclaradoMaximo)
            throw new ValorDeclaradoExcedidoExcepcion(ValorDeclaradoMaximo);

        return vigentes.First(r => valorDeclarado <= r.Hasta).Porcentaje;
    }
}
