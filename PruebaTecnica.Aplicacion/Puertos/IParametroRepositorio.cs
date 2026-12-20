using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida para consultar la parametrización de tarifas.</summary>
public interface IParametroRepositorio
{
    /// <summary>Obtiene los parámetros y rangos guardados en la base de datos.</summary>
    Task<ConfiguracionTarifaria> ObtenerAsync(CancellationToken cancelacion);
}
