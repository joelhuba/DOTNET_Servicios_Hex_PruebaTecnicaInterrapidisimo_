namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida que agrupa varias operaciones en una sola transacción.</summary>
public interface IUnidadDeTrabajo
{
    /// <summary>Ejecuta la operación y confirma sus cambios. Si ocurre un error, los revierte.</summary>
    Task<T> EjecutarAsync<T>(Func<CancellationToken, Task<T>> operacion, CancellationToken cancelacion);
}
