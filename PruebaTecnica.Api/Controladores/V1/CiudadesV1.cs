using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Aplicacion.CasoDeUso.Ciudades;
using PruebaTecnica.Aplicacion.DTOs.Ciudades;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1;

/// <summary>Consulta del catálogo de ciudades.</summary>
[ApiController]
[Authorize]
[Route("api/v1/ciudades")]
public sealed class CiudadesV1(ISender mediador) : ControllerBase
{
    /// <summary>Lista las ciudades disponibles para el origen y el destino.</summary>
    [HttpGet]
    public async Task<RespuestaGeneral<IReadOnlyList<CiudadDto>>> Listar(CancellationToken cancelacion)
    {
        var ciudades = await mediador.Send(new ObtenerCiudadesConsulta(), cancelacion);
        var resultado = ciudades.Select(c => new CiudadDto(c.IdCiudad, c.Nombre)).ToList();
        return RespuestaGeneral<IReadOnlyList<CiudadDto>>.Ok(resultado, "Ciudades consultadas.");
    }
}
