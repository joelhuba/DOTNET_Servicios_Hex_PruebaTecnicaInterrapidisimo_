using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida para consultar usuarios.</summary>
public interface IUsuarioRepositorio
{
    /// <summary>Obtiene un usuario por su nombre, o nulo si no existe.</summary>
    Task<Usuario?> ObtenerAsync(string nombre, CancellationToken cancelacion);
}
