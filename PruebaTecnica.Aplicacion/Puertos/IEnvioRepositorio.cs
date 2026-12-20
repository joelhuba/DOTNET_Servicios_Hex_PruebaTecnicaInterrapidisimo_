using PruebaTecnica.Aplicacion.DTOs.Reportes;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida para guardar y consultar envíos.</summary>
public interface IEnvioRepositorio
{
    /// <summary>Agrega el envío a la unidad de trabajo, que lo guarda al confirmar sus cambios.</summary>
    void Agregar(Envio envio);

    /// <summary>Obtiene un envío por su número de remesa, o nulo si no existe.</summary>
    Task<Envio?> ObtenerAsync(long numeroRemesa, CancellationToken cancelacion);

    /// <summary>Obtiene las filas del reporte, de la venta más reciente a la más antigua.</summary>
    Task<IReadOnlyList<VentaDto>> ConsultarVentasAsync(CancellationToken cancelacion);
}
