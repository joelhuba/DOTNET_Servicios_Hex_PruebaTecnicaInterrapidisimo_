using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;

namespace PruebaTecnica.Infraestructura.Adaptadores;

/// <summary>Adaptador de EF Core para los usuarios.</summary>
internal sealed class RepositorioUsuario(LogisticaContexto contexto) : IUsuarioRepositorio
{
    /// <summary>Consulta un usuario por su nombre, sin seguimiento de cambios.</summary>
    public Task<Usuario?> ObtenerAsync(string nombre, CancellationToken cancelacion)
        => contexto.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Nombre == nombre, cancelacion);
}
