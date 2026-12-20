using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace PruebaTecnica.Test.Integracion;

internal sealed class BaseDatosTemporal : IAsyncDisposable
{
    internal static string ContrasenaOperador { get; } = RandomNumberGenerator.GetHexString(32);
    private const string Prefijo = "pruebatecnica_integracion_";
    private readonly string nombre = Prefijo + Guid.NewGuid().ToString("N");
    private readonly string conexion;

    internal BaseDatosTemporal()
    {
        var origen = Environment.GetEnvironmentVariable("PRUEBAS_CONEXION_SQL");
        var configuracion = string.IsNullOrWhiteSpace(origen)
            ? new MySqlConnectionStringBuilder("Server=127.0.0.1;Port=3306;User ID=root;SslMode=Required")
            {
                Password = Environment.GetEnvironmentVariable("MYSQL_ROOT_PASSWORD")
                    ?? throw new InvalidOperationException("Configure PRUEBAS_CONEXION_SQL o MYSQL_ROOT_PASSWORD para las pruebas.")
            }
            : new MySqlConnectionStringBuilder(origen);
        configuracion.Database = nombre;
        configuracion.Pooling = false;

        conexion = configuracion.ConnectionString;
    }

    internal WebApplicationFactory<Program> CrearApi() => new ApiTemporal(conexion);

    private sealed class ApiTemporal(string cadena) : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Las decisiones de Program.cs ocurren antes de ConfigureWebHost.
            builder.ConfigureHostConfiguration(config => config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Configuracion:CargarArchivoLocal"] = "false",
                    ["Telemetria:Activa"] = "false"
                }));
            return base.CreateHost(builder);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("ConnectionStrings:Logistica", cadena);
            builder.UseSetting("DatosIniciales:Contrasena", ContrasenaOperador);
        }
    }

    internal async Task CambiarParametroAsync(string codigo, decimal valor)
    {
        await using var contexto = CrearContexto();
        var filas = await contexto.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE Parametros SET Valor = {valor} WHERE Codigo = {codigo}");
        Assert.Equal(1, filas);
    }

    internal async Task CambiarPorcentajeRangoAsync(int idRango, decimal porcentaje)
    {
        await using var contexto = CrearContexto();
        var filas = await contexto.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE RangosValorDeclarado SET Porcentaje = {porcentaje} WHERE IdRango = {idRango}");
        Assert.Equal(1, filas);
    }

    private DbContext CrearContexto() => new(new DbContextOptionsBuilder().UseMySQL(conexion).Options);

    public async ValueTask DisposeAsync()
    {
        var catalogo = new MySqlConnectionStringBuilder(conexion).Database;
        if (catalogo != nombre || !catalogo.StartsWith(Prefijo, StringComparison.Ordinal)
            || !Guid.TryParseExact(catalogo.AsSpan(Prefijo.Length), "N", out _))
            throw new InvalidOperationException("Solo se permite eliminar el catálogo temporal de esta prueba.");

        await using var contexto = CrearContexto();
        await contexto.Database.EnsureDeletedAsync();
    }
}
