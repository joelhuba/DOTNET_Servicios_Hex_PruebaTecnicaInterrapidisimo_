using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.Excepciones;
using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Dominio.Servicios;

/// <summary>Servicio de dominio que aplica las reglas de cobro de un envío.</summary>
public sealed class ServicioLiquidacion
{
    /// <summary>
    /// Liquida el envío: suma a la tarifa base los kilos adicionales, aplica el recargo sobre el flete y calcula
    /// el IVA sobre el subtotal.
    /// </summary>
    /// <param name="paquete">Paquete con su peso, dimensiones y valor declarado.</param>
    /// <param name="configuracion">Parámetros tarifarios vigentes.</param>
    /// <returns>Desglose con los importes redondeados a dos decimales.</returns>
    /// <exception cref="ValorDeclaradoExcedidoExcepcion">El valor declarado supera el máximo permitido.</exception>
    /// <exception cref="VolumenExcedidoExcepcion">El volumen supera el máximo permitido.</exception>
    public Liquidacion Calcular(Paquete paquete, ConfiguracionTarifaria configuracion)
    {
        ArgumentNullException.ThrowIfNull(paquete);
        ArgumentNullException.ThrowIfNull(configuracion);

        decimal porcentajeRecargo = configuracion.ObtenerPorcentajeRecargo(paquete.ValorDeclarado);
        decimal volumen = paquete.Dimensiones.CalcularVolumen();
        if (volumen > configuracion.VolumenMaximo)
            throw new VolumenExcedidoExcepcion(configuracion.VolumenMaximo);

        try
        {
            decimal kilosAdicionales = Math.Max(0m, paquete.Peso - configuracion.PesoBase);
            decimal bruto = Redondear(configuracion.TarifaBase + kilosAdicionales * configuracion.ValorKiloAdicional);

            // El valor declarado selecciona el porcentaje. La base del recargo es el flete.
            decimal recargo = Redondear(bruto * (porcentajeRecargo / 100m));
            decimal subtotal = bruto + recargo;
            decimal iva = Redondear(subtotal * (configuracion.PorcentajeIva / 100m));

            return new Liquidacion(
                volumen, bruto, porcentajeRecargo, recargo, subtotal,
                configuracion.PorcentajeIva, iva, subtotal + iva);
        }
        catch (OverflowException error)
        {
            throw new ExcepcionDominio("El importe del envío excede la capacidad de liquidación.", error);
        }
    }

    /// <summary>Redondea a dos decimales. Los valores intermedios se alejan de cero: 0,125 pasa a 0,13.</summary>
    private static decimal Redondear(decimal importe) =>
        Math.Round(importe, 2, MidpointRounding.AwayFromZero);
}
