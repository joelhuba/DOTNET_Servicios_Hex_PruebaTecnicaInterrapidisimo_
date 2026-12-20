using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1;

/// <summary>Comprobación de disponibilidad para usuarios autenticados.</summary>
[ApiController]
[Authorize]
[Route("api/v1/salud")]
public sealed class HealthCheckV1 : ControllerBase
{
    /// <summary>Confirma que la API responde. No comprueba la base de datos.</summary>
    [HttpGet]
    public RespuestaGeneral<EstadoApi> Consultar() =>
        RespuestaGeneral<EstadoApi>.Ok(new EstadoApi("Disponible"), "Servicio disponible.");
}

/// <summary>Estado informado por la API.</summary>
public sealed record EstadoApi(string Estado);
