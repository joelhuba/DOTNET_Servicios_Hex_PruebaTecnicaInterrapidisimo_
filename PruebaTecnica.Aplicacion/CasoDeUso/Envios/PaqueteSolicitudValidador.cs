using FluentValidation;
using PruebaTecnica.Aplicacion.DTOs.Envios;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Envios;

/// <summary>Reglas de entrada para el peso, las medidas y el valor declarado.</summary>
public sealed class PaqueteSolicitudValidador : AbstractValidator<PaqueteSolicitud>
{
    /// <summary>Define las reglas de cada campo, que se detienen en su primer error.</summary>
    public PaqueteSolicitudValidador()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        ValidarMedida(RuleFor(x => x.Largo));
        ValidarMedida(RuleFor(x => x.Ancho));
        ValidarMedida(RuleFor(x => x.Alto));
        ValidarMedida(RuleFor(x => x.Peso));

        RuleFor(x => x.ValorDeclarado)
            .GreaterThan(0m).WithMessage("El valor declarado debe ser mayor que cero.")
            .PrecisionScale(18, 2, true).WithMessage("El valor declarado admite 16 enteros y 2 decimales.");
    }

    /// <summary>Exige un valor positivo con un máximo de 6 enteros y 3 decimales.</summary>
    private static void ValidarMedida(IRuleBuilderInitial<PaqueteSolicitud, decimal> regla) =>
        regla.GreaterThan(0m).WithMessage("{PropertyName} debe ser mayor que cero.")
            .PrecisionScale(9, 3, true).WithMessage("{PropertyName} admite 6 enteros y 3 decimales.");
}
