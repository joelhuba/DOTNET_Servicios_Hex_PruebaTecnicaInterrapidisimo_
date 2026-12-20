namespace PruebaTecnica.Dominio.Excepciones;

/// <summary>Excepción base para el incumplimiento de una regla de negocio.</summary>
public class ExcepcionDominio(string mensaje, Exception? causa = null) : Exception(mensaje, causa);
