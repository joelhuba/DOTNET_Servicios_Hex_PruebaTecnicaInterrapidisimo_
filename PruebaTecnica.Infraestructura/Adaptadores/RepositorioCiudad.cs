using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;

namespace PruebaTecnica.Infraestructura.Adaptadores;

/// <summary>Adaptador de EF Core para el catálogo de ciudades.</summary>
internal sealed class RepositorioCiudad(LogisticaContexto contexto) : ICiudadRepositorio
{
    /// <summary>Consulta las ciudades ordenadas por nombre, sin seguimiento de cambios.</summary>
    public async Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken cancelacion)
        => await contexto.Ciudades.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(cancelacion);

    /// <summary>Consulta una ciudad por su código.</summary>
    public Task<Ciudad?> ObtenerAsync(int idCiudad, CancellationToken cancelacion)
        => contexto.Ciudades.AsNoTracking().SingleOrDefaultAsync(c => c.IdCiudad == idCiudad, cancelacion);
}
