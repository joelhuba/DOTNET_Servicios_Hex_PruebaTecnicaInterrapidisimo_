using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;

namespace PruebaTecnica.Infraestructura.Adaptadores;

/// <summary>Adaptador de EF Core para el contador de remesas.</summary>
internal sealed class RepositorioConsecutivo(LogisticaContexto contexto) : IConsecutivoRepositorio
{
    /// <summary>
    /// Incrementa el contador en la base de datos y devuelve el número asignado. El bloqueo de la fila impide que
    /// dos ventas obtengan el mismo.
    /// </summary>
    /// <param name="cancelacion">Token para cancelar la operación.</param>
    /// <returns>Siguiente número de remesa.</returns>
    /// <exception cref="InvalidOperationException">No hay una transacción activa o no existe el contador.</exception>
    public async Task<long> SiguienteRemesaAsync(CancellationToken cancelacion)
    {
        if (contexto.Database.CurrentTransaction is null)
            throw new InvalidOperationException("El consecutivo requiere una transacción de venta.");

        // InnoDB mantiene el bloqueo de escritura hasta confirmar o revertir la venta.
        var contador = contexto.Consecutivos.Where(c => c.Codigo == "Remesa");
        var filas = await contador.ExecuteUpdateAsync(
            cambios => cambios.SetProperty(c => c.UltimoNumero, c => c.UltimoNumero + 1), cancelacion);
        if (filas != 1)
            throw new InvalidOperationException("No se encontró el contador de remesas.");
        return await contador.Select(c => c.UltimoNumero).SingleAsync(cancelacion);
    }
}
