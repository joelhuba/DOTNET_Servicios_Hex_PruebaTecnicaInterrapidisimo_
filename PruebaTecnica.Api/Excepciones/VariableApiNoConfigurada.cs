namespace PruebaTecnica.Api.Excepciones;

/// <summary>Indica que falta una variable de configuración de la API o que su valor no es válido.</summary>
internal sealed class VariableApiNoConfigurada(string mensaje) : InvalidOperationException(mensaje);
