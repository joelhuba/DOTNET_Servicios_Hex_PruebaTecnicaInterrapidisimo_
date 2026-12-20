namespace PruebaTecnica.Aplicacion.DTOs.Autenticacion;

/// <summary>Token de acceso, fecha de vencimiento y nombre del usuario autenticado.</summary>
public sealed record AutenticacionRespuesta(string Token, DateTimeOffset ExpiraEn, string Usuario);
