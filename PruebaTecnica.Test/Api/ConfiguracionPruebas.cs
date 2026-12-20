using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Api.Excepciones;

namespace PruebaTecnica.Test.Api;

public sealed class ConfiguracionPruebas
{
    [Theory]
    [InlineData("Development", true, "local")]
    [InlineData("Development", false, "json")]
    [InlineData("Production", true, "json")]
    public async Task ElArchivoSoloAplicaEnDesarrolloYSinSobrescribirArgumentos(
        string entorno, bool cargar, string esperado)
    {
        var carpeta = Directory.CreateTempSubdirectory("logistica-env-");
        try
        {
            await File.WriteAllTextAsync(Path.Combine(carpeta.FullName, "appsettings.json"),
                """{"Ejemplo":{"Origen":"json","Vacio":"predeterminado"}}""");
            await File.WriteAllTextAsync(Path.Combine(carpeta.FullName, ".env"),
                "Ejemplo__Origen=local\nEjemplo__Forzado=local\nEjemplo__Vacio=\n");
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ContentRootPath = carpeta.FullName,
                EnvironmentName = entorno,
                Args = ["--Ejemplo:Forzado=argumento", $"--Configuracion:CargarArchivoLocal={cargar}"]
            });
            builder.CargarArchivoLocal();
            await using var app = builder.Build();
            Assert.Equal(esperado, app.Configuration["Ejemplo:Origen"]);
            Assert.Equal("predeterminado", app.Configuration["Ejemplo:Vacio"]);
            Assert.Equal("argumento", app.Configuration["Ejemplo:Forzado"]);
            Assert.NotEqual("local", Environment.GetEnvironmentVariable("Ejemplo__Origen"));
        }
        finally
        {
            carpeta.Delete(recursive: true);
        }
    }

    [Fact]
    public void NoRequiereCredencialesDeDynatracePorDefecto() =>
        Assert.Null(ConfiguracionTelemetria.Leer(new ConfigurationManager()));

    [Theory]
    [InlineData("Activa", "duda")]
    [InlineData("NombreServicio", "")]
    [InlineData("Token", "")]
    [InlineData("Token", "prueba,otra=cabecera")]
    [InlineData("Esquema", "Basic")]
    [InlineData("EndpointLogs", "http://receptor.invalid/v1/logs")]
    [InlineData("EndpointLogs", "https://receptor.invalid/v1/traces")]
    [InlineData("EndpointTrazas", "https://receptor.invalid/v1/traces?token=privado")]
    public void RechazaTelemetriaIncompletaSinRevelarValores(string campo, string valor)
    {
        var datos = TelemetriaDePrueba();
        datos[$"Telemetria:{campo}"] = valor;
        var error = Assert.Throws<VariableApiNoConfigurada>(() => ConfiguracionTelemetria.Leer(datos));
        Assert.Contains(campo, error.Message);
        Assert.DoesNotContain("credencial-prueba", error.Message);
        Assert.DoesNotContain("privado", error.Message);
    }

    internal static ConfigurationManager TelemetriaDePrueba() => new()
    {
        ["Telemetria:Activa"] = "true",
        ["Telemetria:NombreServicio"] = "api-prueba",
        ["Telemetria:Token"] = "credencial-prueba",
        ["Telemetria:EndpointLogs"] = "https://receptor.invalid/v1/logs",
        ["Telemetria:EndpointTrazas"] = "https://receptor.invalid/v1/traces"
    };
}
