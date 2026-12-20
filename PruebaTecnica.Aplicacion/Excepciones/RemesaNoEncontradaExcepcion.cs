namespace PruebaTecnica.Aplicacion.Excepciones;

/// <summary>Indica que no existe un envío con el número de remesa consultado.</summary>
public sealed class RemesaNoEncontradaExcepcion(long numero)
    : Exception($"No se encontró la remesa {numero}.");
