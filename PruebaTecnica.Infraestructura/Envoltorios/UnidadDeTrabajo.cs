using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;
using System.Data;

namespace PruebaTecnica.Infraestructura.Envoltorios;

/// <summary>Implementa la unidad de trabajo con una transacción de EF Core.</summary>
internal sealed class UnidadDeTrabajo(LogisticaContexto contexto) : IUnidadDeTrabajo
{
    /// <summary>
    /// Ejecuta la operación con aislamiento Serializable, guarda los cambios y confirma. Si ocurre un error, la
    /// transacción se revierte al cerrarse.
    /// </summary>
    public async Task<T> EjecutarAsync<T>(Func<CancellationToken, Task<T>> operacion, CancellationToken cancelacion)
    {
   
        await using var transaccion = await contexto.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancelacion);
        var resultado = await operacion(cancelacion);
        await contexto.SaveChangesAsync(cancelacion);
        await transaccion.CommitAsync(cancelacion);
        return resultado;
    }
}
