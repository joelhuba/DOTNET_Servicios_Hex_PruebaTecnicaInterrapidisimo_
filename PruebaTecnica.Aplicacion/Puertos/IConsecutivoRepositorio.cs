namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida para asignar los números de remesa.</summary>
public interface IConsecutivoRepositorio
{
    /// <summary>
    /// Incrementa el contador en uno y devuelve el nuevo número. Debe ejecutarse dentro de una transacción.
    /// </summary>
    Task<long> SiguienteRemesaAsync(CancellationToken cancelacion);
}
