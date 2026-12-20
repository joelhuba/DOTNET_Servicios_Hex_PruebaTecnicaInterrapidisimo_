using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Aplicacion.CasoDeUso.Parametros;
using PruebaTecnica.Aplicacion.DTOs.Parametros;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1;

/// <summary>Consulta de la parametrización de tarifas.</summary>
[ApiController]
[Authorize]
[Route("api/v1/parametros")]
public sealed class ParametrosV1(ISender mediador) : ControllerBase
{
    /// <summary>
    /// Devuelve los parámetros vigentes. La respuesta no se almacena en caché para reflejar los cambios de
    /// inmediato.
    /// </summary>
    [HttpGet]
    [ResponseCache(NoStore = true)]
    public async Task<RespuestaGeneral<ParametrosDto>> Obtener(CancellationToken cancelacion)
    {
        var tarifas = await mediador.Send(new ObtenerParametrosConsulta(), cancelacion);
        return RespuestaGeneral<ParametrosDto>.Ok(ParametrosDto.Desde(tarifas), "Parámetros consultados.");
    }
}
