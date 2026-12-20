using PruebaTecnica.Dominio.Excepciones;

namespace PruebaTecnica.Dominio.ObjetosDeValor;

/// <summary>Medidas del paquete en metros. Todas deben ser mayores que cero.</summary>
public sealed record Dimensiones(decimal Largo, decimal Ancho, decimal Alto)
{
    public decimal Largo { get; } = ValidarMedida(Largo, "largo");
    public decimal Ancho { get; } = ValidarMedida(Ancho, "ancho");
    public decimal Alto { get; } = ValidarMedida(Alto, "alto");

    /// <summary>Calcula el volumen en metros cúbicos: largo por ancho por alto.</summary>
    /// <returns>Volumen del paquete, sin redondear a dos decimales.</returns>
    /// <exception cref="ExcepcionDominio">
    /// El resultado es demasiado pequeño o demasiado grande para representarse.
    /// </exception>
    public decimal CalcularVolumen()
    {
        try
        {
            decimal volumen = Largo * Ancho * Alto;
            return volumen > 0
                ? volumen
                : throw new ExcepcionDominio("Las dimensiones son demasiado pequeñas para calcular el volumen.");
        }
        catch (OverflowException error)
        {
            throw new ExcepcionDominio("Las dimensiones exceden la capacidad de cálculo del volumen.", error);
        }
    }

    /// <summary>
    /// Devuelve la medida si es positiva. En caso contrario, lanza una excepción de dominio con su nombre.
    /// </summary>
    private static decimal ValidarMedida(decimal medida, string nombre) =>
        medida > 0 ? medida : throw new ExcepcionDominio($"La medida de {nombre} debe ser mayor que cero.");
}
