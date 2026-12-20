using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Aplicacion.CasoDeUso.Facturas;
using PruebaTecnica.Aplicacion.DTOs.Facturas;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1;

/// <summary>Consulta de facturas de venta.</summary>
[ApiController]
[Authorize]
[Route("api/v1/envios")]
public sealed class FacturasV1(ISender mediador) : ControllerBase
{
    /// <summary>Devuelve los datos para imprimir la factura de una remesa.</summary>
    [HttpGet("{numeroRemesa:long}/factura")]
    public async Task<RespuestaGeneral<FacturaRespuesta>> Obtener(long numeroRemesa, CancellationToken cancelacion)
    {
        var factura = await mediador.Send(new ObtenerFacturaConsulta(numeroRemesa), cancelacion);
        return RespuestaGeneral<FacturaRespuesta>.Ok(FacturaRespuesta.Desde(factura), "Factura consultada.");
    }
}
