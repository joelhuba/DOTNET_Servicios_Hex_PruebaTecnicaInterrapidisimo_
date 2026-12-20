using MediatR;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Parametros;

/// <summary>Solicita los parámetros tarifarios vigentes.</summary>
public sealed record ObtenerParametrosConsulta : IRequest<ConfiguracionTarifaria>;

/// <summary>Caso de uso para consultar los parámetros tarifarios.</summary>
public sealed class ObtenerParametrosManejador(IParametroRepositorio parametros)
    : IRequestHandler<ObtenerParametrosConsulta, ConfiguracionTarifaria>
{
    /// <summary>Devuelve las tarifas, los límites, el IVA y los rangos de recargo.</summary>
    public Task<ConfiguracionTarifaria> Handle(ObtenerParametrosConsulta consulta, CancellationToken cancelacion)
        => parametros.ObtenerAsync(cancelacion);
}
