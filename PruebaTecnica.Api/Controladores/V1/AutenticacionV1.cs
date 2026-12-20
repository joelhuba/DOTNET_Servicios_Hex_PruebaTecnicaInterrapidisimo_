using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Aplicacion.CasoDeUso.Autenticacion;
using PruebaTecnica.Aplicacion.DTOs.Autenticacion;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1;

/// <summary>Punto de acceso público para iniciar sesión.</summary>
[ApiController]
[AllowAnonymous]
[Route("api/v1/autenticacion")]
public sealed class AutenticacionV1(ISender mediador) : ControllerBase
{
    /// <summary>Autentica al usuario y devuelve un token JWT con su fecha de vencimiento.</summary>
    [HttpPost("login")]
    public async Task<RespuestaGeneral<AutenticacionRespuesta>> IniciarSesion(
        AutenticarUsuarioSolicitud solicitud, CancellationToken cancelacion)
    {
        var sesion = await mediador.Send(new AutenticarUsuarioConsulta(solicitud), cancelacion);
        return RespuestaGeneral<AutenticacionRespuesta>.Ok(sesion, "Inicio de sesión exitoso.");
    }
}
