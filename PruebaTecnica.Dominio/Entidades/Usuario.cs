namespace PruebaTecnica.Dominio.Entidades;

/// <summary>Usuario de la aplicación. Conserva el hash y la sal de su contraseña, nunca el texto original.</summary>
public sealed record Usuario(int IdUsuario, string Nombre, byte[] Hash, byte[] Sal);
