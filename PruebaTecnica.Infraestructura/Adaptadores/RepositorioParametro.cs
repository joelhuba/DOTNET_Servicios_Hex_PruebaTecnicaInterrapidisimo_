using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.ObjetosDeValor;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;

namespace PruebaTecnica.Infraestructura.Adaptadores;

/// <summary>Adaptador de EF Core para la parametrización de tarifas.</summary>
internal sealed class RepositorioParametro(LogisticaContexto contexto) : IParametroRepositorio
{
    /// <summary>
    /// Lee los parámetros y rangos en cada llamada, por lo que un cambio en la base se aplica sin recompilar.
    /// </summary>
    public async Task<ConfiguracionTarifaria> ObtenerAsync(CancellationToken cancelacion)
    {
        var valores = await contexto.Parametros.AsNoTracking()
            .ToDictionaryAsync(p => p.Codigo, p => p.Valor, cancelacion);
        var rangos = await contexto.RangosValorDeclarado.AsNoTracking()
            .OrderBy(r => r.Hasta)
            .Select(r => new RangoValorDeclarado(r.Hasta, r.Porcentaje))
            .ToListAsync(cancelacion);

        return new ConfiguracionTarifaria(
            valores[nameof(ConfiguracionTarifaria.TarifaBase)],
            valores[nameof(ConfiguracionTarifaria.PesoBase)],
            valores[nameof(ConfiguracionTarifaria.ValorKiloAdicional)],
            valores[nameof(ConfiguracionTarifaria.ValorDeclaradoMaximo)],
            valores[nameof(ConfiguracionTarifaria.VolumenMaximo)],
            valores[nameof(ConfiguracionTarifaria.PorcentajeIva)],
            rangos);
    }
}
