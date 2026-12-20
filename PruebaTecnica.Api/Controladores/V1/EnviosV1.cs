using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using PruebaTecnica.Aplicacion.CasoDeUso.Envios;
using PruebaTecnica.Aplicacion.CasoDeUso.Liquidaciones;
using PruebaTecnica.Aplicacion.DTOs.Envios;
using PruebaTecnica.Aplicacion.DTOs.Liquidaciones;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1;

/// <summary>Cotización, registro y consulta de envíos.</summary>
[ApiController]
[Authorize]
[Route("api/v1/envios")]
public sealed class EnviosV1(ISender mediador) : ControllerBase
{
    /// <summary>Calcula el valor de un envío sin registrarlo.</summary>
    [HttpPost("cotizar")]
    public async Task<RespuestaGeneral<LiquidacionDto>> Cotizar(PaqueteSolicitud solicitud, CancellationToken cancelacion)
    {
        var cotizacion = await mediador.Send(new CotizarEnvioConsulta(solicitud), cancelacion);
        return RespuestaGeneral<LiquidacionDto>.Ok(LiquidacionDto.Desde(cotizacion), "Envío cotizado.");
    }

    /// <summary>Registra la venta con el usuario del token y devuelve el número de remesa asignado.</summary>
    [HttpPost]
    [ProducesResponseType<RespuestaGeneral<EnvioRespuesta>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<RespuestaGeneral<EnvioRespuesta>>> Registrar(
        RegistrarEnvioSolicitud solicitud, CancellationToken cancelacion)
    {
        var idUsuario = int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);
        var envio = await mediador.Send(new RegistrarEnvioComando(solicitud, idUsuario), cancelacion);
        var respuesta = RespuestaGeneral<EnvioRespuesta>.Ok(EnvioRespuesta.Desde(envio), "Envío registrado.");
        return CreatedAtAction(nameof(Consultar), new { envio.NumeroRemesa }, respuesta);
    }

    /// <summary>Consulta un envío por su número de remesa.</summary>
    [HttpGet("{numeroRemesa:long}")]
    public async Task<RespuestaGeneral<EnvioRespuesta>> Consultar(long numeroRemesa, CancellationToken cancelacion)
    {
        var envio = await mediador.Send(new ObtenerEnvioConsulta(numeroRemesa), cancelacion);
        return RespuestaGeneral<EnvioRespuesta>.Ok(EnvioRespuesta.Desde(envio), "Envío consultado.");
    }

    /// <summary>Devuelve los datos para imprimir la guía de una remesa.</summary>
    [HttpGet("{numeroRemesa:long}/guia")]
    public Task<RespuestaGeneral<EnvioRespuesta>> ObtenerGuia(long numeroRemesa, CancellationToken cancelacion)
        => Consultar(numeroRemesa, cancelacion);
}
