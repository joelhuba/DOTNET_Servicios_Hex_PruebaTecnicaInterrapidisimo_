using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Aplicacion.DTOs.Reportes;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;

namespace PruebaTecnica.Infraestructura.Adaptadores;

/// <summary>Adaptador de EF Core para los envíos.</summary>
internal sealed class RepositorioEnvio(LogisticaContexto contexto) : IEnvioRepositorio
{
    /// <summary>Marca el envío para insertarlo cuando se guarden los cambios.</summary>
    public void Agregar(Envio envio) => contexto.Envios.Add(envio);

    /// <summary>Consulta un envío por su número de remesa, sin seguimiento de cambios.</summary>
    public Task<Envio?> ObtenerAsync(long numeroRemesa, CancellationToken cancelacion) =>
        contexto.Envios.AsNoTracking().SingleOrDefaultAsync(e => e.NumeroRemesa == numeroRemesa, cancelacion);

    /// <summary>Consulta solo las columnas del reporte, de la remesa más reciente a la más antigua.</summary>
    public async Task<IReadOnlyList<VentaDto>> ConsultarVentasAsync(CancellationToken cancelacion)
        => await contexto.Envios.AsNoTracking()
            .OrderByDescending(e => e.NumeroRemesa)
            .Select(e => new VentaDto(e.NumeroRemesa, e.FechaRegistro, e.Remitente.Ciudad, e.Remitente.Direccion,
                e.Destinatario.Ciudad, e.Destinatario.Direccion, e.Peso, e.ValorDeclarado, e.Liquidacion.Total))
            .ToListAsync(cancelacion);
}
