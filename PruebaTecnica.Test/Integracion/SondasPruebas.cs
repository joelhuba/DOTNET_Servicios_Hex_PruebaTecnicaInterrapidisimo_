using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Trace;

namespace PruebaTecnica.Test.Integracion;

public sealed class SondasPruebas
{
    [Fact]
    public async Task LasSondasOperativasNoAbrenLaRutaDeSaludProtegida()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = api.CreateClient();
        Assert.Equal("false", api.Services.GetRequiredService<IConfiguration>()["Configuracion:CargarArchivoLocal"]);
        Assert.Null(api.Services.GetService<TracerProvider>());
        foreach (var ruta in new[] { "/estado/vivo", "/estado/listo" })
        {
            using var respuesta = await cliente.GetAsync(ruta);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(cuerpo.GetProperty("operacionExitosa").GetBoolean());
            Assert.Empty(cuerpo.GetProperty("errores").EnumerateArray());
            Assert.Equal(ruta == "/estado/vivo" ? "Activo" : "Listo", cuerpo.GetProperty("resultado").GetString());
        }

        using var salud = await cliente.GetAsync("/api/v1/salud");
        Assert.Equal(HttpStatusCode.Unauthorized, salud.StatusCode);
    }
}
