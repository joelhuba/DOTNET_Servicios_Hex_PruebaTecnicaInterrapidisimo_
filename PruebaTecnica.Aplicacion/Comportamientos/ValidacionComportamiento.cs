using FluentValidation;
using MediatR;

namespace PruebaTecnica.Aplicacion.Comportamientos;

/// <summary>Paso de MediatR que valida cada solicitud antes de que llegue a su manejador.</summary>
public sealed class ValidacionComportamiento<TSolicitud, TRespuesta>(
    IEnumerable<IValidator<TSolicitud>> validadores) : IPipelineBehavior<TSolicitud, TRespuesta>
    where TSolicitud : notnull
{
    /// <summary>Ejecuta los validadores registrados y continúa solo si la solicitud es válida.</summary>
    /// <exception cref="ValidationException">La solicitud no cumple alguna regla.</exception>
    public async Task<TRespuesta> Handle(TSolicitud solicitud, RequestHandlerDelegate<TRespuesta> siguiente,
        CancellationToken cancelacion)
    {
        foreach (var validador in validadores)
            await validador.ValidateAndThrowAsync(solicitud, cancelacion);

        return await siguiente();
    }
}
