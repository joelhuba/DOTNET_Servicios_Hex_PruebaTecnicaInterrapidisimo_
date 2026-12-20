using System.Linq.Expressions;
using FluentValidation;

namespace PruebaTecnica.Aplicacion.Envoltorios;

/// <summary>Aplica las reglas del DTO al mensaje sin añadir el nombre del envoltorio a los errores.</summary>
public abstract class ValidadorSolicitud<TMensaje, TSolicitud> : AbstractValidator<TMensaje>
{
    /// <summary>Enlaza el validador con el DTO contenido en el mensaje.</summary>
    protected ValidadorSolicitud(Expression<Func<TMensaje, TSolicitud>> seleccionar, IValidator<TSolicitud> validador)
        => RuleFor(seleccionar).NotNull().SetValidator(validador).OverridePropertyName("");
}
