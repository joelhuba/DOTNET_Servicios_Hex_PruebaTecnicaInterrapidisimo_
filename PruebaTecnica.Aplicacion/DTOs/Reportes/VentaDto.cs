namespace PruebaTecnica.Aplicacion.DTOs.Reportes;

/// <summary>Fila del reporte de ventas.</summary>
public sealed record VentaDto(
    long NumeroRemesa, DateTimeOffset FechaRegistro, string CiudadOrigen, string DireccionOrigen,
    string CiudadDestino, string DireccionDestino, decimal Peso, decimal ValorDeclarado, decimal Total);
