namespace PruebaTecnica.Aplicacion.Excepciones;

/// <summary>Indica que el usuario o la contraseña son incorrectos, sin revelar cuál de los dos falló.</summary>
public sealed class CredencialesInvalidasExcepcion() : Exception(Constantes.Mensajes.DatosIncorrectos);
