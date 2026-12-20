namespace PruebaTecnica.Dominio.Entidades;

/// <summary>Ciudad del catálogo. Su identificador es el código DANE del municipio.</summary>
public sealed record Ciudad(int IdCiudad, string Nombre);
