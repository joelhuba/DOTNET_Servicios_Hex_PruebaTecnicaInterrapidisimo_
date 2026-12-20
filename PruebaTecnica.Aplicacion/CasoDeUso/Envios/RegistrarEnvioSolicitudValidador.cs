using FluentValidation;
using PruebaTecnica.Aplicacion.DTOs.Envios;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Envios;

/// <summary>Reglas de entrada para registrar una venta.</summary>
public sealed class RegistrarEnvioSolicitudValidador : AbstractValidator<RegistrarEnvioSolicitud>
{
    /// <summary>Exige remitente, destinatario y paquete, y aplica las reglas de cada uno.</summary>
    public RegistrarEnvioSolicitudValidador()
    {
        var validarParticipante = new ParticipanteSolicitudValidador();

        RuleFor(x => x.Remitente)
            .NotNull().WithMessage("El remitente es obligatorio.")
            .SetValidator(validarParticipante);

        RuleFor(x => x.Destinatario)
            .NotNull().WithMessage("El destinatario es obligatorio.")
            .SetValidator(validarParticipante);

        RuleFor(x => x.Paquete)
            .NotNull().WithMessage("El paquete es obligatorio.")
            .SetValidator(new PaqueteSolicitudValidador());

        RuleFor(x => x.TotalEsperado)
            .GreaterThan(0m).WithMessage("El total esperado debe ser mayor que cero.")
            .PrecisionScale(18, 2, true).WithMessage("El total esperado admite 16 enteros y 2 decimales.");
    }
}
