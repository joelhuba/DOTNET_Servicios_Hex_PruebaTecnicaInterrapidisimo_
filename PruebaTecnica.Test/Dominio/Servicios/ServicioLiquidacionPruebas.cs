using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.Excepciones;
using PruebaTecnica.Dominio.ObjetosDeValor;
using PruebaTecnica.Dominio.Servicios;

namespace PruebaTecnica.Test.Dominio.Servicios;

public sealed class ServicioLiquidacionPruebas
{
    private readonly ServicioLiquidacion servicio = new();
    private static readonly Dimensiones Unidad = new(1m, 1m, 1m);
    private static readonly ConfiguracionTarifaria Tarifas = new(
        TarifaBase: 45_000m,
        PesoBase: 5m,
        ValorKiloAdicional: 2_000m,
        ValorDeclaradoMaximo: 1_500_000m,
        VolumenMaximo: 1.2m,
        PorcentajeIva: 19m,
        Rangos:
        [
            new(100_000m, 1m),
            new(500_000m, 1.5m),
            new(750_000m, 2.5m),
            new(1_000_000m, 3m),
            new(1_500_000m, 4m)
        ]);

    [Fact]
    public void LiquidaEnvioEstandar()
    {
        Paquete paquete = new(4m, new Dimensiones(0.4m, 0.3m, 0.2m), 80_000m);
        Liquidacion esperada = new(0.024m, 45_000m, 1m, 450m, 45_450m, 19m, 8_635.50m, 54_085.50m);

        Assert.Equal(esperada, servicio.Calcular(paquete, Tarifas));
    }

    [Fact]
    public void LiquidaEnvioIntermedio()
    {
        Paquete paquete = new(8m, new Dimensiones(0.5m, 0.5m, 0.4m), 600_000m);
        Liquidacion esperada = new(0.1m, 51_000m, 2.5m, 1_275m, 52_275m, 19m, 9_932.25m, 62_207.25m);

        Assert.Equal(esperada, servicio.Calcular(paquete, Tarifas));
    }

    [Fact]
    public void LiquidaEnvioPesado()
    {
        Paquete paquete = new(15m, Unidad, 1_200_000m);
        Liquidacion esperada = new(1m, 65_000m, 4m, 2_600m, 67_600m, 19m, 12_844m, 80_444m);

        Assert.Equal(esperada, servicio.Calcular(paquete, Tarifas));
    }

    public static TheoryData<decimal, decimal> CortesTarifarios => new()
    {
        { 1m, 1m },
        { 100_000m, 1m },
        { 100_001m, 1.5m },
        { 500_000m, 1.5m },
        { 500_001m, 2.5m },
        { 750_000m, 2.5m },
        { 750_001m, 3m },
        { 1_000_000m, 3m },
        { 1_000_001m, 4m },
        { 1_500_000m, 4m }
    };

    [Theory]
    [MemberData(nameof(CortesTarifarios))]
    public void AplicaElPorcentajeDelPrimerLimiteInclusivo(decimal valorDeclarado, decimal porcentaje)
    {
        Paquete paquete = new(5m, Unidad, valorDeclarado);

        Assert.Equal(porcentaje, servicio.Calcular(paquete, Tarifas).PorcentajeRecargo);
    }

    [Fact]
    public void RechazaUnPesoPorEncimaDelValorDeclaradoMaximo()
    {
        Paquete paquete = new(5m, Unidad, 1_500_001m);

        Assert.Throws<ValorDeclaradoExcedidoExcepcion>(() => servicio.Calcular(paquete, Tarifas));
    }

    [Fact]
    public void AlSubirElMaximoExtiendeElPorcentajeDelTramoConMayorLimite()
    {
        var tarifas = Tarifas with
        {
            ValorDeclaradoMaximo = 2_000_000m,
            Rangos = [new(1_500_000m, 5m), new(100_000m, 1m)]
        };

        var resultado = servicio.Calcular(new Paquete(4m, Unidad, 2_000_000m), tarifas);

        Assert.Equal(5m, resultado.PorcentajeRecargo);
        Assert.Equal(56_227.50m, resultado.Total);
        Assert.Equal(1_500_000m, tarifas.Rangos[0].Hasta);
        Assert.Throws<ValorDeclaradoExcedidoExcepcion>(
            () => servicio.Calcular(new Paquete(4m, Unidad, 2_000_000.01m), tarifas));
    }

    public static TheoryData<decimal, int, decimal> MaximosReducidos => new()
    {
        { 75_000m, 1, 1m },
        { 500_000m, 2, 1.5m },
        { 600_000m, 3, 2.5m }
    };

    [Theory]
    [MemberData(nameof(MaximosReducidos))]
    public void AlBajarElMaximoConservaElPorcentajeDelTramoQueLoIncluye(
        decimal maximo, int cantidadRangos, decimal porcentaje)
    {
        var tarifas = Tarifas with { ValorDeclaradoMaximo = maximo };
        var vigentes = tarifas.ObtenerRangosVigentes();

        Assert.Equal(cantidadRangos, vigentes.Count);
        Assert.Equal(new RangoValorDeclarado(maximo, porcentaje), vigentes[^1]);
        Assert.Equal(porcentaje, servicio.Calcular(new Paquete(4m, Unidad, maximo), tarifas).PorcentajeRecargo);
    }

    [Fact]
    public void AceptaElVolumenMaximoExacto()
    {
        Paquete paquete = new(5m, new Dimensiones(1.2m, 1m, 1m), 100_000m);

        Assert.Equal(1.2m, servicio.Calcular(paquete, Tarifas).Volumen);
    }

    [Fact]
    public void RechazaVolumenDe1_21MetrosCubicos()
    {
        Paquete paquete = new(5m, new Dimensiones(1.21m, 1m, 1m), 100_000m);

        Assert.Throws<VolumenExcedidoExcepcion>(() => servicio.Calcular(paquete, Tarifas));
    }

    [Fact]
    public void RechazaElVolumenExcesivoDelEjemplo()
    {
        Paquete paquete = new(5m, new Dimensiones(1.5m, 1m, 0.9m), 100_000m);

        Assert.Throws<VolumenExcedidoExcepcion>(() => servicio.Calcular(paquete, Tarifas));
    }

    [Fact]
    public void NoRedondeaElVolumenAntesDeEvaluarElLimite()
    {
        Paquete paquete = new(5m, new Dimensiones(1.201m, 1m, 1m), 100_000m);

        Assert.Throws<VolumenExcedidoExcepcion>(() => servicio.Calcular(paquete, Tarifas));
    }

    public static TheoryData<decimal, decimal> Pesos => new()
    {
        { 0.001m, 45_000m },
        { 5m, 45_000m },
        { 5.001m, 45_002m },
        { 5.5m, 46_000m },
        { 6m, 47_000m }
    };

    [Theory]
    [MemberData(nameof(Pesos))]
    public void CobraProporcionalmenteElExcesoDePeso(decimal peso, decimal bruto)
    {
        Paquete paquete = new(peso, Unidad, 100_000m);

        Assert.Equal(bruto, servicio.Calcular(paquete, Tarifas).ValorBruto);
    }

    [Fact]
    public void AplicaLosParametrosRecibidosAunqueLosRangosEstenDesordenados()
    {
        Paquete paquete = new(4m, Unidad, 75_000m);
        ConfiguracionTarifaria ajustada = new(30_000m, 2m, 1_000m, 90_000m, 1m, 10m,
            [new(100_000m, 5m), new(80_000m, 2m)]);
        Liquidacion esperada = new(1m, 32_000m, 2m, 640m, 32_640m, 10m, 3_264m, 35_904m);

        Assert.Equal(esperada, servicio.Calcular(paquete, ajustada));
    }

    [Fact]
    public void RespetaLosTopesMasRestrictivosDeUnaNuevaConfiguracion()
    {
        Paquete paquete = new(4m, Unidad, 75_000m);

        Assert.Throws<VolumenExcedidoExcepcion>(
            () => servicio.Calcular(paquete, Tarifas with { VolumenMaximo = 0.99m }));
        Assert.Throws<ValorDeclaradoExcedidoExcepcion>(
            () => servicio.Calcular(paquete, Tarifas with { ValorDeclaradoMaximo = 74_999m }));
    }

    [Fact]
    public void RedondeaElRecargoAntesDeCalcularElIva()
    {
        Paquete paquete = new(1m, Unidad, 75_000m);
        var resultado = servicio.Calcular(paquete, Tarifas with { TarifaBase = 10.50m });

        Assert.Equal(0.11m, resultado.Recargo);
        Assert.Equal(10.61m, resultado.Subtotal);
        Assert.Equal(2.02m, resultado.Iva);
        Assert.Equal(12.63m, resultado.Total);
    }

    [Fact]
    public void RedondeaMedioCentavoDelIvaHaciaArriba()
    {
        Paquete paquete = new(1m, Unidad, 75_000m);
        var resultado = servicio.Calcular(paquete, Tarifas with { TarifaBase = 10m, PorcentajeIva = 5m });

        Assert.Equal(0.51m, resultado.Iva);
        Assert.Equal(10.61m, resultado.Total);
    }

    [Fact]
    public void DistingueErroresDeConfiguracionDeRechazosDeLaVenta()
    {
        Paquete paquete = new(4m, Unidad, 75_000m);
        ConfiguracionTarifaria[] invalidas =
        [
            Tarifas with { TarifaBase = 0m },
            Tarifas with { PesoBase = -1m },
            Tarifas with { ValorKiloAdicional = -1m },
            Tarifas with { VolumenMaximo = 0m },
            Tarifas with { ValorDeclaradoMaximo = 0m },
            Tarifas with { PorcentajeIva = 101m },
            Tarifas with { Rangos = [] },
            Tarifas with { Rangos = [new(1_500_000m, 1m), new(1_500_000m, 2m)] },
            Tarifas with { Rangos = [new(1_500_000m, -0.01m)] },
            Tarifas with { Rangos = [new(1_500_000m, 101m)] },
            Tarifas with { Rangos = [new(0m, 1m)] }
        ];

        foreach (var configuracion in invalidas)
            Assert.Throws<ConfiguracionTarifariaInvalidaExcepcion>(() => servicio.Calcular(paquete, configuracion));
    }

    [Fact]
    public void RechazaElDesbordamientoDeLaLiquidacion()
    {
        Paquete paquete = new(decimal.MaxValue, Unidad, 10m);

        Assert.Throws<ExcepcionDominio>(() => servicio.Calcular(paquete, Tarifas));
    }
}
