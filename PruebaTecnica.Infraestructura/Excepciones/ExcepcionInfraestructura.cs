namespace PruebaTecnica.Infraestructura.Excepciones;

/// <summary>Indica un error de configuración de la capa de infraestructura.</summary>
internal sealed class ExcepcionInfraestructura(string mensaje) : Exception(mensaje);
