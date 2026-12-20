using MediatR;
using PruebaTecnica.Aplicacion.Excepciones;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Facturas;

/// <summary>Solicita la factura de una remesa.</summary>
public sealed record ObtenerFacturaConsulta(long NumeroRemesa) : IRequest<Factura>;

/// <summary>Caso de uso para consultar la factura de una venta.</summary>
public sealed class ObtenerFacturaManejador(IEnvioRepositorio envios) : IRequestHandler<ObtenerFacturaConsulta, Factura>
{
    /// <summary>Obtiene el envío y genera su factura con los importes originales.</summary>
    /// <exception cref="RemesaNoEncontradaExcepcion">No existe un envío con ese número.</exception>
    public async Task<Factura> Handle(ObtenerFacturaConsulta consulta, CancellationToken cancelacion)
    {
        var envio = await envios.ObtenerAsync(consulta.NumeroRemesa, cancelacion)
            ?? throw new RemesaNoEncontradaExcepcion(consulta.NumeroRemesa);
        return envio.GenerarFactura();
    }
}
