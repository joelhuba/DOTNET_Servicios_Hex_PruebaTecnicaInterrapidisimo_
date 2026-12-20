using FluentValidation;
using PruebaTecnica.Aplicacion.Envoltorios;
using MediatR;
using PruebaTecnica.Aplicacion.DTOs.Envios;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.ObjetosDeValor;
using PruebaTecnica.Dominio.Servicios;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Liquidaciones;

/// <summary>Solicita la cotización de un paquete sin registrar la venta.</summary>
public sealed record CotizarEnvioConsulta(PaqueteSolicitud Paquete) : IRequest<Liquidacion>;

/// <summary>Valida los datos del paquete antes de cotizar.</summary>
public sealed class CotizarEnvioConsultaValidador(IValidator<PaqueteSolicitud> validador)
    : ValidadorSolicitud<CotizarEnvioConsulta, PaqueteSolicitud>(x => x.Paquete, validador);

/// <summary>Caso de uso para cotizar un envío.</summary>
public sealed class CotizarEnvioManejador(IParametroRepositorio parametros, ServicioLiquidacion servicio)
    : IRequestHandler<CotizarEnvioConsulta, Liquidacion>
{
    /// <summary>Liquida el paquete con los parámetros vigentes en la base de datos.</summary>
    public async Task<Liquidacion> Handle(CotizarEnvioConsulta consulta, CancellationToken cancelacion)
        => servicio.Calcular(consulta.Paquete.ADominio(), await parametros.ObtenerAsync(cancelacion));
}

/// <summary>Conversión de los datos del paquete recibidos por la API.</summary>
internal static class PaqueteExtensiones
{
    /// <summary>Convierte la solicitud en la entidad de dominio, que vuelve a comprobar sus reglas.</summary>
    public static Paquete ADominio(this PaqueteSolicitud datos)
        => new(datos.Peso, new Dimensiones(datos.Largo, datos.Ancho, datos.Alto), datos.ValorDeclarado);
}
