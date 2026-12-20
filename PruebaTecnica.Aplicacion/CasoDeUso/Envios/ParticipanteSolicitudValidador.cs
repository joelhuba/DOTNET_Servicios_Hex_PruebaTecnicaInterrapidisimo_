using FluentValidation;
using PruebaTecnica.Aplicacion.DTOs.Envios;
using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Envios;

/// <summary>Reglas de entrada para los datos del remitente y del destinatario.</summary>
public sealed class ParticipanteSolicitudValidador : AbstractValidator<ParticipanteSolicitud>
{
    /// <summary>Define las reglas de documento, nombres, ciudad, dirección y teléfono.</summary>
    public ParticipanteSolicitudValidador()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.TipoDocumento)
            .IsInEnum().WithMessage("Seleccione un tipo de documento válido.");

        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es obligatorio.")
            .MaximumLength(30).WithMessage("El documento admite hasta 30 caracteres.")
            .Must((participante, numero) => Documento.EsValido(participante.TipoDocumento, numero))
            .WithMessage("Use solo dígitos para CC, CE y NIT. El pasaporte admite letras y dígitos.");

        RuleFor(x => x.PrimerNombre)
            .NotEmpty().WithMessage("El primer nombre es obligatorio.")
            .Must(NombreValido).WithMessage("El primer nombre admite hasta 80 letras.");

        RuleFor(x => x.PrimerApellido)
            .NotEmpty().WithMessage("El primer apellido es obligatorio.")
            .Must(NombreValido).WithMessage("El primer apellido admite hasta 80 letras.");

        RuleFor(x => x.SegundoNombre)
            .Must(NombreValido).WithMessage("El segundo nombre admite hasta 80 letras.");

        RuleFor(x => x.SegundoApellido)
            .Must(NombreValido).WithMessage("El segundo apellido admite hasta 80 letras.");

        RuleFor(x => x.IdCiudad)
            .GreaterThan(0).WithMessage("Seleccione una ciudad.");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es obligatoria.")
            .MaximumLength(200).WithMessage("La dirección admite hasta 200 caracteres.")
            .Must(direccion => direccion.Any(char.IsLetterOrDigit)
                && direccion.All(c => char.IsLetter(c) || char.IsAsciiDigit(c) || c is ' ' or '#' or '-'))
            .WithMessage("Ingrese una dirección con letras, números, espacios, numeral o guion.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(20).WithMessage("El teléfono admite hasta 20 dígitos.")
            .Must(telefono => telefono.All(char.IsAsciiDigit))
            .WithMessage("El teléfono solo admite dígitos sin espacios.");
    }

    /// <summary>Acepta un valor nulo o un máximo de 80 letras, sin espacios ni símbolos.</summary>
    private static bool NombreValido(string? valor) =>
        valor is null || (valor.Length <= 80 && valor.All(char.IsLetter));
}
