namespace PruebaTecnica.Aplicacion.DTOs.Autenticacion;

/// <summary>Credenciales enviadas para iniciar sesión.</summary>
public sealed record AutenticarUsuarioSolicitud(string Usuario, string Contrasena);
