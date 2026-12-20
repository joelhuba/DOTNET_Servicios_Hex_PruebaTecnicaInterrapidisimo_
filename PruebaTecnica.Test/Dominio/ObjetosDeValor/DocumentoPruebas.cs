using PruebaTecnica.Dominio.Enumeraciones;
using PruebaTecnica.Dominio.Excepciones;
using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Test.Dominio.ObjetosDeValor;

public sealed class DocumentoPruebas
{
    [Theory]
    [InlineData(TipoDocumento.CC, "012345")]
    [InlineData(TipoDocumento.CE, "012345")]
    [InlineData(TipoDocumento.NIT, "012345")]
    [InlineData(TipoDocumento.Pasaporte, "AZ01X")]
    public void ConservaElNumeroOriginal(TipoDocumento tipo, string numero)
    {
        var documento = new Documento(tipo, numero);

        Assert.Equal(numero, documento.Numero);
        Assert.Equal(tipo, documento.Tipo);
    }

    [Theory]
    [InlineData(TipoDocumento.CC, "123X")]
    [InlineData(TipoDocumento.CE, "123 4")]
    [InlineData(TipoDocumento.NIT, "123-4")]
    [InlineData(TipoDocumento.Pasaporte, "AB%4")]
    [InlineData(TipoDocumento.CC, "")]
    [InlineData((TipoDocumento)10, "1234")]
    public void RechazaElFormatoIncompatibleConElTipo(TipoDocumento tipo, string numero)
    {
        Assert.Throws<ExcepcionDominio>(() => new Documento(tipo, numero));
    }
}
