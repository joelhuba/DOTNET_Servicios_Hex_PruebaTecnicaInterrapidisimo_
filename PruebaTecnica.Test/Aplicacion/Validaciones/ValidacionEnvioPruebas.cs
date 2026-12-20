using System.Text.Json;
using PruebaTecnica.Aplicacion.CasoDeUso.Envios;
using PruebaTecnica.Aplicacion.DTOs.Envios;
using PruebaTecnica.Dominio.Enumeraciones;

namespace PruebaTecnica.Test.Aplicacion.Validaciones;

public sealed class ValidacionEnvioPruebas
{
    private static readonly ParticipanteSolicitud Participante = new(
        TipoDocumento.CC, "01234567", "Ángela", null, "Muñoz", "", 1, "Carrera 5 # 6-07", "3001234567");

    private static readonly PaqueteSolicitud Paquete = new(0.4m, 0.3m, 0.2m, 4m, 80000m);

    private readonly RegistrarEnvioSolicitudValidador _validador = new();

    [Fact]
    public void AceptaTildesEnesPasaportesYSoloLosNombresObligatorios()
    {
        var destinatario = Participante with
        {
            TipoDocumento = TipoDocumento.Pasaporte, NumeroDocumento = "AB123", SegundoNombre = "Andrés"
        };

        var resultado = _validador.Validate(new RegistrarEnvioSolicitud(Participante, destinatario, Paquete));

        Assert.True(resultado.IsValid, resultado.ToString());
    }

    [Fact]
    public void ExigeTipoDocumentoEnJsonAunqueCCSeaElValorPredeterminado()
    {
        var error = Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<ParticipanteSolicitud>("""{"NumeroDocumento":"123"}"""));
        Assert.Contains("TipoDocumento", error.Message);
    }

    [Fact]
    public void ExigeLosTresBloquesDelEnvio()
    {
        var resultado = _validador.Validate(new RegistrarEnvioSolicitud(null!, null!, null!));

        Assert.Equal(["Remitente", "Destinatario", "Paquete"], resultado.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void InformaLaRutaDelCampoInvalidoDeCadaParticipante()
    {
        var origen = Participante with { PrimerNombre = "Ana3", SegundoNombre = "A B", Telefono = "1 2" };
        var destino = Participante with { PrimerApellido = "", SegundoApellido = "Ñ!", IdCiudad = 0, Direccion = "$%" };

        var resultado = _validador.Validate(new RegistrarEnvioSolicitud(origen, destino, Paquete));

        var campos = resultado.Errors.Select(e => e.PropertyName).ToHashSet();
        Assert.Contains("Remitente.PrimerNombre", campos);
        Assert.Contains("Remitente.SegundoNombre", campos);
        Assert.Contains("Remitente.Telefono", campos);
        Assert.Contains("Destinatario.PrimerApellido", campos);
        Assert.Contains("Destinatario.SegundoApellido", campos);
        Assert.Contains("Destinatario.IdCiudad", campos);
        Assert.Contains("Destinatario.Direccion", campos);
    }

    [Theory]
    [InlineData(TipoDocumento.CC, "42A")]
    [InlineData(TipoDocumento.CE, "42-1")]
    [InlineData(TipoDocumento.NIT, "12 3")]
    [InlineData(TipoDocumento.Pasaporte, "CC.77")]
    [InlineData(TipoDocumento.Pasaporte, null)]
    [InlineData((TipoDocumento)9, "123")]
    public void RechazaDocumentosInvalidos(TipoDocumento tipo, string? numero)
    {
        var origen = Participante with { TipoDocumento = tipo, NumeroDocumento = numero! };
        var resultado = _validador.Validate(new RegistrarEnvioSolicitud(origen, Participante, Paquete));

        Assert.Contains(resultado.Errors, e => e.PropertyName == "Remitente.NumeroDocumento");
    }

    [Theory]
    [InlineData("300 122")]
    [InlineData("300a22")]
    [InlineData("123\n")]
    [InlineData("١٢٣")]
    [InlineData(null)]
    public void SoloAdmiteDigitosAsciiEnElTelefono(string? telefono)
    {
        var destino = Participante with { Telefono = telefono! };
        var resultado = _validador.Validate(new RegistrarEnvioSolicitud(Participante, destino, Paquete));

        Assert.Equal("Destinatario.Telefono", Assert.Single(resultado.Errors).PropertyName);
    }

    [Fact]
    public void ValidaLasMedidasPesoEImportesAntesDeLiquidar()
    {
        var invalido = new PaqueteSolicitud(0m, -1m, 0.0001m, 1000000m, 10.005m);
        var solicitud = new RegistrarEnvioSolicitud(Participante, Participante, invalido, -1m);

        var resultado = _validador.Validate(solicitud);

        Assert.Equal(["Paquete.Largo", "Paquete.Ancho", "Paquete.Alto", "Paquete.Peso",
            "Paquete.ValorDeclarado", "TotalEsperado"], resultado.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void DelegaLosTopesConfigurablesAlDominio()
    {
        var paquete = new PaqueteSolicitud(1.5m, 1m, 0.9m, 1.005m, 1500000.01m);
        var solicitud = new RegistrarEnvioSolicitud(Participante, Participante, paquete, 54085.50m);

        Assert.True(_validador.Validate(solicitud).IsValid);
    }
}
