using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Aplicacion.CasoDeUso.Reportes;
using PruebaTecnica.Aplicacion.DTOs.Reportes;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1;

/// <summary>Consulta de reportes.</summary>
[ApiController]
[Authorize]
[Route("api/v1/reportes")]
public sealed class ReportesV1(ISender mediador) : ControllerBase
{
    /// <summary>Devuelve las ventas registradas, de la más reciente a la más antigua.</summary>
    [HttpGet("ventas")]
    public async Task<RespuestaGeneral<IReadOnlyList<VentaDto>>> ConsultarVentas(CancellationToken cancelacion)
    {
        var ventas = await mediador.Send(new ConsultarVentasConsulta(), cancelacion);
        return RespuestaGeneral<IReadOnlyList<VentaDto>>.Ok(ventas, "Ventas consultadas.");
    }
}
