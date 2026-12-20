namespace PruebaTecnica.Dominio.Excepciones;

/// <summary>Indica que los parámetros o rangos guardados en la base de datos no permiten liquidar un envío.</summary>
public sealed class ConfiguracionTarifariaInvalidaExcepcion(string mensaje) : Exception(mensaje);
