using MediatR;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Ciudades;

/// <summary>Solicita el catálogo de ciudades.</summary>
public sealed record ObtenerCiudadesConsulta : IRequest<IReadOnlyList<Ciudad>>;

/// <summary>Caso de uso para consultar las ciudades disponibles.</summary>
public sealed class ObtenerCiudadesManejador(ICiudadRepositorio ciudades)
    : IRequestHandler<ObtenerCiudadesConsulta, IReadOnlyList<Ciudad>>
{
    /// <summary>Devuelve las ciudades ordenadas por nombre.</summary>
    public Task<IReadOnlyList<Ciudad>> Handle(ObtenerCiudadesConsulta consulta, CancellationToken cancelacion)
        => ciudades.ListarAsync(cancelacion);
}
