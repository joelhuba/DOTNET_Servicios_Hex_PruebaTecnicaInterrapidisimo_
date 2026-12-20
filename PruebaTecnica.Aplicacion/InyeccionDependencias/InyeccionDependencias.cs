using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnica.Aplicacion.Comportamientos;
using PruebaTecnica.Dominio.Servicios;

namespace PruebaTecnica.Aplicacion.InyeccionDependencias;

/// <summary>Registro de los servicios de la capa de aplicación.</summary>
public static class InyeccionDependencias
{
    /// <summary>Registra MediatR, los validadores, el servicio de liquidación y el reloj del sistema.</summary>
    public static IServiceCollection AgregarCapaAplicacion(this IServiceCollection servicios)
    {
        var ensamblado = typeof(InyeccionDependencias).Assembly;
        servicios.AddMediatR(opciones =>
        {
            opciones.RegisterServicesFromAssembly(ensamblado);
            opciones.AddOpenBehavior(typeof(ValidacionComportamiento<,>));
        });
        servicios.AddValidatorsFromAssembly(ensamblado);
        servicios.AddSingleton<ServicioLiquidacion>();
        servicios.AddSingleton(TimeProvider.System);
        return servicios;
    }
}
