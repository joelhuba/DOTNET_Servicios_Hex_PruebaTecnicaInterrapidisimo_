using FluentValidation;
using PruebaTecnica.Aplicacion.Envoltorios;
using MediatR;
using PruebaTecnica.Aplicacion.DTOs.Autenticacion;
using PruebaTecnica.Aplicacion.Excepciones;
using PruebaTecnica.Aplicacion.Puertos;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Autenticacion;

/// <summary>Solicita la autenticación de un usuario.</summary>
public sealed record AutenticarUsuarioConsulta(AutenticarUsuarioSolicitud Solicitud) : IRequest<AutenticacionRespuesta>;

/// <summary>Valida las credenciales recibidas antes de ejecutar el caso de uso.</summary>
public sealed class AutenticarUsuarioConsultaValidador(IValidator<AutenticarUsuarioSolicitud> validador)
    : ValidadorSolicitud<AutenticarUsuarioConsulta, AutenticarUsuarioSolicitud>(x => x.Solicitud, validador);

/// <summary>Caso de uso de inicio de sesión.</summary>
public sealed class AutenticarUsuarioManejador(IUsuarioRepositorio usuarios,
    IServicioContrasena contrasenas, IServicioTokenJwt tokens)
    : IRequestHandler<AutenticarUsuarioConsulta, AutenticacionRespuesta>
{
    /// <summary>Busca el usuario, verifica su contraseña y genera el token de acceso.</summary>
    /// <exception cref="CredencialesInvalidasExcepcion">El usuario no existe o la contraseña es incorrecta.</exception>
    public async Task<AutenticacionRespuesta> Handle(AutenticarUsuarioConsulta consulta, CancellationToken cancelacion)
    {
        var solicitud = consulta.Solicitud;
        var usuario = await usuarios.ObtenerAsync(solicitud.Usuario, cancelacion);
        if (usuario is null || !contrasenas.Verificar(solicitud.Contrasena, usuario.Hash, usuario.Sal))
            throw new CredencialesInvalidasExcepcion();

        return tokens.Generar(usuario.IdUsuario, usuario.Nombre);
    }
}
