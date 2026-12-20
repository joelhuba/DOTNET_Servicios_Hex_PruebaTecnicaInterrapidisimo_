using FluentValidation;
using PruebaTecnica.Aplicacion.DTOs.Autenticacion;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Autenticacion;

/// <summary>Reglas de entrada para el inicio de sesión.</summary>
public sealed class AutenticarUsuarioSolicitudValidador : AbstractValidator<AutenticarUsuarioSolicitud>
{
    /// <summary>Define los campos obligatorios y su longitud máxima.</summary>
    public AutenticarUsuarioSolicitudValidador()
    {
        RuleFor(x => x.Usuario)
            .NotEmpty().WithMessage("El usuario es obligatorio.")
            .MaximumLength(100).WithMessage("El usuario admite hasta 100 caracteres.");

        RuleFor(x => x.Contrasena)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MaximumLength(256).WithMessage("La contraseña admite hasta 256 caracteres.");
    }
}
