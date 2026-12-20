using MediatR;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Aplicacion.DTOs.Reportes;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Reportes;

/// <summary>Solicita el reporte de ventas.</summary>
public sealed record ConsultarVentasConsulta : IRequest<IReadOnlyList<VentaDto>>;

/// <summary>Caso de uso para consultar las ventas registradas.</summary>
public sealed class ConsultarVentasManejador(IEnvioRepositorio envios)
    : IRequestHandler<ConsultarVentasConsulta, IReadOnlyList<VentaDto>>
{
    /// <summary>Devuelve las ventas, de la más reciente a la más antigua.</summary>
    public Task<IReadOnlyList<VentaDto>> Handle(ConsultarVentasConsulta consulta, CancellationToken cancelacion)
        => envios.ConsultarVentasAsync(cancelacion);
}
