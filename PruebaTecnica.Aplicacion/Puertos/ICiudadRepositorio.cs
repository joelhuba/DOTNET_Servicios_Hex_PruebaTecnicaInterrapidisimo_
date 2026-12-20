using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida para consultar el catálogo de ciudades.</summary>
public interface ICiudadRepositorio
{
    /// <summary>Obtiene todas las ciudades ordenadas por nombre.</summary>
    Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken cancelacion);

    /// <summary>Obtiene una ciudad, o nulo si no existe.</summary>
    Task<Ciudad?> ObtenerAsync(int idCiudad, CancellationToken cancelacion);
}
