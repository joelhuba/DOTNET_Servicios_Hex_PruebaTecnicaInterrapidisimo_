using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.Excepciones;
using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Test.Dominio.Entidades;

public sealed class PaquetePruebas
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void RechazaPesoOValorDeclaradoNoPositivos(int peso, int valorDeclarado)
    {
        Assert.Throws<ExcepcionDominio>(() => new Paquete(peso, new Dimensiones(1, 1, 1), valorDeclarado));
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(-1, -1, 1)]
    [InlineData(1, -1, -1)]
    [InlineData(-1, 1, -1)]
    public void RechazaMedidasNoPositivasAunqueElProductoSeaPositivo(int largo, int ancho, int alto)
    {
        Assert.Throws<ExcepcionDominio>(() => new Dimensiones(largo, ancho, alto));
    }

    [Fact]
    public void RechazaVolumenesFueraDeLaPrecisionAdmitida()
    {
        Dimensiones enormes = new(decimal.MaxValue, 2m, 1m);
        Dimensiones diminutas = new(0.0000000001m, 0.0000000001m, 0.0000000001m);

        Assert.Throws<ExcepcionDominio>(() => enormes.CalcularVolumen());
        Assert.Throws<ExcepcionDominio>(() => diminutas.CalcularVolumen());
    }
}
