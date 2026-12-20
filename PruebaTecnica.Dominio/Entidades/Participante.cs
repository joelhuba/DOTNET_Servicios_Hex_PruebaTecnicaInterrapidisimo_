using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Dominio.Entidades;

/// <summary>Datos del remitente o del destinatario tal como se registraron en la venta.</summary>
public sealed class Participante
{
    public required Documento Documento { get; init; }
    public required string PrimerNombre { get; init; }
    public string? SegundoNombre { get; init; }
    public required string PrimerApellido { get; init; }
    public string? SegundoApellido { get; init; }
    public required int IdCiudad { get; init; }
    public required string Ciudad { get; init; }
    public required string Direccion { get; init; }
    public required string Telefono { get; init; }
}
