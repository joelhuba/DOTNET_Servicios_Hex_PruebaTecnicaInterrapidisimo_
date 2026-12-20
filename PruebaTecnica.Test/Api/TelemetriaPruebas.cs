using System.Collections.Concurrent;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Exporter;
using OpenTelemetry.Trace;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Api.Extensiones;

namespace PruebaTecnica.Test.Api;

[CollectionDefinition("Telemetria", DisableParallelization = true)]
public sealed class ColeccionTelemetria;

[Collection("Telemetria")]
public sealed class TelemetriaPruebas
{
    [Theory]
    [InlineData("Bearer")]
    [InlineData("Api-Token")]
    public async Task ExportaLogsYTrazasSinEnviarDatosDelCliente(string esquema)
    {
        var datos = ConfiguracionPruebas.TelemetriaDePrueba();
        datos["Telemetria:Esquema"] = esquema;
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.AgregarTelemetria(ConfiguracionTelemetria.Leer(datos)!);
        using var receptor = new ReceptorLocal();
        builder.Services.PostConfigureAll<OtlpExporterOptions>(opciones =>
            opciones.HttpClientFactory = () => new HttpClient(receptor, disposeHandler: false));

        await using (var app = builder.Build())
        {
            app.UsarRegistroPeticiones();
            app.MapGet("/api/v1/envios/{remesa}", () => "respuesta-privada");
            await app.StartAsync();
            using var cliente = app.GetTestClient();
            cliente.DefaultRequestHeaders.Add("Authorization", "Bearer token-cliente");
            app.Logger.LogError("mensaje-interno");
            var respuesta = await cliente.GetStringAsync("/api/v1/envios/12345678901?dato=confidencial");
            Assert.Equal("respuesta-privada", respuesta);
            // TestServer puede entregar el cuerpo antes de que ASP.NET Core cierre la actividad.
            var trazas = app.Services.GetRequiredService<TracerProvider>();
            for (var intento = 0; intento < 50; intento++)
            {
                trazas.ForceFlush(1000);
                if (receptor.Envios.Any(envio => envio.Ruta == "/v1/traces")) break;
                await Task.Delay(20);
            }
            await app.StopAsync();
        }

        Assert.Contains(receptor.Envios, envio => envio.Ruta == "/v1/logs");
        Assert.Contains(receptor.Envios, envio => envio.Ruta == "/v1/traces");
        Assert.All(receptor.Envios, envio =>
        {
            Assert.Equal($"{esquema} credencial-prueba", envio.Autorizacion);
            Assert.Equal("application/x-protobuf", envio.Formato);
            Assert.Contains("api-prueba", envio.Cuerpo);
            Assert.Contains("envios/{remesa}", envio.Cuerpo);
            foreach (var dato in new[] { "12345678901", "confidencial", "token-cliente",
                "credencial-prueba", "mensaje-interno", "respuesta-privada" })
                Assert.DoesNotContain(dato, envio.Cuerpo);
        });
    }

    private sealed class ReceptorLocal : HttpMessageHandler
    {
        public ConcurrentBag<(string Ruta, string? Autorizacion, string? Formato, string Cuerpo)> Envios { get; } = [];

        protected override HttpResponseMessage Send(HttpRequestMessage solicitud, CancellationToken cancelacion) =>
            SendAsync(solicitud, cancelacion).GetAwaiter().GetResult();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage solicitud,
            CancellationToken cancelacion)
        {
            var cuerpo = await solicitud.Content!.ReadAsByteArrayAsync(cancelacion);
            Envios.Add((solicitud.RequestUri!.AbsolutePath, solicitud.Headers.Authorization?.ToString(),
                solicitud.Content.Headers.ContentType?.MediaType, Encoding.UTF8.GetString(cuerpo)));
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK);
        }
    }
}
