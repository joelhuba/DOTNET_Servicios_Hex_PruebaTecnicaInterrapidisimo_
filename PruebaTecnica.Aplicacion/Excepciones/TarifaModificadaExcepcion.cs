namespace PruebaTecnica.Aplicacion.Excepciones;

/// <summary>Indica que el total cambió entre la cotización y la confirmación de la venta.</summary>
public sealed class TarifaModificadaExcepcion(decimal totalActual)
    : Exception(Constantes.Mensajes.TarifaModificada)
{
    /// <summary>Total calculado con las tarifas vigentes.</summary>
    public decimal TotalActual { get; } = totalActual;
}
