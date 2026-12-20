using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PruebaTecnica.Aplicacion.Puertos;

namespace PruebaTecnica.Test.Integracion;

public sealed class ApiLogisticaPruebas
{
    private sealed record Paquete(decimal Largo = 0.4m, decimal Ancho = 0.3m, decimal Alto = 0.2m,
        decimal Peso = 4m, decimal ValorDeclarado = 80_000m);

    private sealed record Persona(string PrimerNombre, int IdCiudad, string NumeroDocumento,
        string TipoDocumento = "CC", string PrimerApellido = "Muñoz", string Telefono = "3112345678",
        string Direccion = "Calle 24 # 5-68");

    private sealed record Venta(Persona Remitente, Persona Destinatario, Paquete Paquete,
        decimal? TotalEsperado = null);

    [Fact]
    public async Task DosInstanciasInicializanElMismoCatalogoSinDuplicarDatos()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var primera = baseDatos.CrearApi();
        await using var segunda = baseDatos.CrearApi();

        // Cada servidor inicia sus propias migraciones y carga inicial contra el mismo MySQL.
        var clientes = await Task.WhenAll(Task.Run(() => CrearCliente(primera)),
            Task.Run(() => CrearCliente(segunda)));
        using var clienteA = clientes[0];
        using var clienteB = clientes[1];
        var venta = await PrepararVenta(clienteA);
        await IniciarSesion(clienteB);

        var ciudades = await LeerJson(await clienteB.GetAsync("ciudades"));
        Assert.Equal(32, ciudades.GetArrayLength());
        var parametros = await LeerJson(await clienteA.GetAsync("parametros"));
        Assert.Equal(5, parametros.GetProperty("rangos").GetArrayLength());
        var primeraVenta = await LeerJson(await clienteA.PostAsJsonAsync("envios", venta), HttpStatusCode.Created);
        var segundaVenta = await LeerJson(await clienteB.PostAsJsonAsync("envios", venta), HttpStatusCode.Created);
        Assert.Equal(1000001L, primeraVenta.GetProperty("numeroRemesa").GetInt64());
        Assert.Equal(1000002L, segundaVenta.GetProperty("numeroRemesa").GetInt64());
    }

    [Fact]
    public async Task AlConsultarConservaFechaUtcDecimalesYTextoDelEnvio()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var inicial = await PrepararVenta(cliente);
        var venta = inicial with
        {
            Remitente = inicial.Remitente with { PrimerNombre = "Ángela", PrimerApellido = "Muñoz" },
            Paquete = new Paquete(0.401m, 0.303m, 0.207m, 5.125m, 600_000.25m)
        };
        var creado = await LeerJson(await cliente.PostAsJsonAsync("envios", venta), HttpStatusCode.Created);
        var detalle = await LeerJson(await cliente.GetAsync("envios/1000001"));
        var fecha = detalle.GetProperty("fechaRegistro").GetDateTimeOffset();
        Assert.Equal(TimeSpan.Zero, fecha.Offset);
        Assert.Equal(creado.GetProperty("fechaRegistro").GetDateTimeOffset(), fecha, TimeSpan.FromMicroseconds(1));
        Assert.Equal("Ángela", detalle.GetProperty("remitente").GetProperty("primerNombre").GetString());
        Assert.Equal("Muñoz", detalle.GetProperty("remitente").GetProperty("primerApellido").GetString());
        Assert.Equal(600_000.25m, detalle.GetProperty("paquete").GetProperty("valorDeclarado").GetDecimal());
        Assert.Equal(0.401m * 0.303m * 0.207m, detalle.GetProperty("liquidacion").GetProperty("volumen").GetDecimal());
        Assert.Equal(Total(creado), Total(detalle));
    }

    [Fact]
    public async Task SwaggerDocumentaSeguridadEjemplosYErrores()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var documento = await cliente.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        Assert.False(documento.TryGetProperty("operacionExitosa", out _));
        var rutas = documento.GetProperty("paths");
        var login = rutas.GetProperty("/api/v1/autenticacion/login").GetProperty("post");
        Assert.False(login.TryGetProperty("security", out var seguridad) && seguridad.GetArrayLength() > 0);
        var esquemas = documento.GetProperty("components").GetProperty("schemas");
        var tiposDocumento = esquemas.GetProperty("TipoDocumento").GetProperty("enum");
        Assert.Equal(["CC", "CE", "NIT", "Pasaporte"], tiposDocumento.EnumerateArray().Select(tipo => tipo.GetString()));
        var referencia = login.GetProperty("responses").GetProperty("200").GetProperty("content")
            .GetProperty("application/json").GetProperty("schema").GetProperty("$ref").GetString()!;
        var esquemaLogin = esquemas.GetProperty(referencia.Split('/')[^1]);
        Assert.True(esquemaLogin.GetProperty("properties").TryGetProperty("resultado", out _));
        Assert.Equal(4, esquemaLogin.GetProperty("required").GetArrayLength());
        var registrar = rutas.GetProperty("/api/v1/envios").GetProperty("post");
        Assert.True(registrar.GetProperty("security")[0].TryGetProperty("Bearer", out _));
        var ejemplo = registrar.GetProperty("requestBody").GetProperty("content").GetProperty("application/json")
            .GetProperty("example");
        Assert.Equal(54_085.50m, ejemplo.GetProperty("totalEsperado").GetDecimal());
        var ejemploValidacion = registrar.GetProperty("responses").GetProperty("400").GetProperty("content")
            .GetProperty("application/problem+json").GetProperty("example");
        VerificarCampoInvalido(ejemploValidacion, "paquete.peso", "El peso debe ser un número.");
        var error = registrar.GetProperty("responses").GetProperty("422").GetProperty("content")
            .GetProperty("application/problem+json");
        VerificarProblema(error.GetProperty("example"), HttpStatusCode.UnprocessableEntity);
        foreach (var parte in error.GetProperty("schema").GetProperty("allOf").EnumerateArray())
        {
            var nombre = parte.GetProperty("$ref").GetString()!.Split('/')[^1];
            Assert.False(esquemas.GetProperty(nombre).TryGetProperty("additionalProperties", out var adicionales)
                && adicionales.ValueKind == JsonValueKind.False);
        }
    }

    [Fact]
    public async Task ConservaRespuestaGeneralEnSaludYErroresDeFormatoYEnrutamiento()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        await PrepararVenta(cliente);

        var salud = await LeerJson(await cliente.GetAsync("salud"));
        Assert.Equal("Disponible", salud.GetProperty("estado").GetString());

        var paquete = new { largo = 1, ancho = 1, alto = 1, peso = "abc", valorDeclarado = 80_000 };
        var formato = await VerificarError(await cliente.PostAsJsonAsync("envios/cotizar", paquete),
            HttpStatusCode.BadRequest);
        VerificarCampoInvalido(formato, "peso", "El peso debe ser un número.");
        using var texto = new StringContent("texto sin formato JSON");
        var medio = await VerificarError(await cliente.PostAsync("envios/cotizar", texto), HttpStatusCode.UnsupportedMediaType);
        Assert.Equal("Envíe la solicitud con el tipo de contenido application/json.", medio.GetProperty("mensaje").GetString());
        await VerificarError(await cliente.GetAsync("ruta-inexistente"), HttpStatusCode.NotFound);
        await VerificarError(await cliente.GetAsync("envios"), HttpStatusCode.MethodNotAllowed);
    }

    [Fact]
    public async Task RechazaTiposDeDocumentoCombinadosOInvalidosSinConsumirRemesas()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);

        foreach (var tipo in new object?[] { "CE, NIT", "CC, CE", "CC, CC", "XYZ", "cc", "CE ", "1", 1, "", null })
        {
            foreach (var participante in new[] { "remitente", "destinatario" })
            {
                var solicitud = JsonSerializer.SerializeToNode(venta, JsonSerializerOptions.Web)!;
                solicitud[participante]!["tipoDocumento"] = JsonSerializer.SerializeToNode(tipo);
                var error = await VerificarError(await cliente.PostAsJsonAsync("envios", solicitud),
                    HttpStatusCode.BadRequest);
                VerificarCampoInvalido(error, $"{participante}.tipoDocumento",
                    "Seleccione un solo tipo de documento entre CC, CE, NIT y Pasaporte.");
            }
        }

        Assert.Empty((await LeerJson(await cliente.GetAsync("reportes/ventas"))).EnumerateArray());
        var envio = await LeerJson(await cliente.PostAsJsonAsync("envios", venta), HttpStatusCode.Created);
        Assert.Equal(1000001, envio.GetProperty("numeroRemesa").GetInt32());
    }

    [Fact]
    public async Task RegistraYDevuelveCadaTipoDeDocumentoPermitido()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);

        foreach (var tipo in new[] { "CC", "CE", "NIT", "Pasaporte" })
        {
            var persona = venta.Remitente with { TipoDocumento = tipo };
            var envio = await LeerJson(await cliente.PostAsJsonAsync("envios", venta with { Remitente = persona }),
                HttpStatusCode.Created);
            Assert.Equal(tipo, envio.GetProperty("remitente").GetProperty("tipoDocumento").GetString());
        }
    }

    [Fact]
    public async Task UnificaLaRutaDelCampoParaErroresDeFormatoYDeValidacion()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);
        var solicitud = JsonSerializer.SerializeToNode(venta, JsonSerializerOptions.Web)!;

        solicitud["paquete"]!["peso"] = "abc";
        var formato = await VerificarError(await cliente.PostAsJsonAsync("envios", solicitud), HttpStatusCode.BadRequest);
        VerificarCampoInvalido(formato, "paquete.peso", "El peso debe ser un número.");

        solicitud["paquete"]!["peso"] = 0;
        var valor = await VerificarError(await cliente.PostAsJsonAsync("envios", solicitud), HttpStatusCode.BadRequest);
        VerificarCampoInvalido(valor, "paquete.peso", "Peso debe ser mayor que cero.");

        solicitud["paquete"]!["peso"] = 4;
        solicitud["destinatario"]!.AsObject().Remove("primerNombre");
        var faltante = await VerificarError(await cliente.PostAsJsonAsync("envios", solicitud), HttpStatusCode.BadRequest);
        VerificarCampoInvalido(faltante, "destinatario.primerNombre", "El primer nombre es obligatorio.");
    }

    [Fact]
    public async Task InformaEnEspanolLosErroresDelCuerpoYDelInicioDeSesion()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);

        foreach (var contenido in new[] { "", "{", "null" })
        {
            using var json = new StringContent(contenido, System.Text.Encoding.UTF8, "application/json");
            var error = await VerificarError(await cliente.PostAsync("autenticacion/login", json), HttpStatusCode.BadRequest);
            VerificarCampoInvalido(error, "cuerpo", "Envíe el cuerpo de la solicitud en formato JSON válido.");
        }

        var invalida = await VerificarError(await cliente.PostAsJsonAsync("autenticacion/login",
            new { usuario = 123, contrasena = "prueba" }), HttpStatusCode.BadRequest);
        VerificarCampoInvalido(invalida, "usuario", "El usuario debe ser texto.");
    }

    [Fact]
    public async Task MantieneElContratoCuandoFaltanPermisos()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var original = baseDatos.CrearApi();
        await using var api = original.WithWebHostBuilder(builder => builder.ConfigureTestServices(servicios =>
            servicios.PostConfigure<AuthorizationOptions>(opciones => opciones.DefaultPolicy =
                new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireClaim("permisoDePrueba").Build())));
        using var cliente = CrearCliente(api);
        await IniciarSesion(cliente);
        await VerificarError(await cliente.GetAsync("reportes/ventas"), HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task MantieneElContratoSinExponerDetallesDeUnFalloInterno()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var original = baseDatos.CrearApi();
        await using var api = original.WithWebHostBuilder(builder => builder.ConfigureTestServices(servicios =>
            servicios.AddScoped<IParametroRepositorio>(_ => throw new InvalidOperationException("Detalle interno de prueba"))));
        using var cliente = CrearCliente(api);
        await IniciarSesion(cliente);
        var problema = await VerificarError(await cliente.GetAsync("parametros"), HttpStatusCode.InternalServerError);
        Assert.DoesNotContain("Detalle interno de prueba", problema.GetRawText());
    }

    [Fact]
    public async Task RevierteLaRemesaReservadaSiLaVentaFallaEnLaTransaccion()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);

        await using (var alcance = api.Services.CreateAsyncScope())
        {
            var unidad = alcance.ServiceProvider.GetRequiredService<IUnidadDeTrabajo>();
            var contador = alcance.ServiceProvider.GetRequiredService<IConsecutivoRepositorio>();
            var fallo = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                unidad.EjecutarAsync<long>(async ct =>
                {
                    Assert.Equal(1000001L, await contador.SiguienteRemesaAsync(ct));
                    throw new InvalidOperationException("Reversión de prueba");
                }, CancellationToken.None));
            Assert.Equal("Reversión de prueba", fallo.Message);
        }
        var envio = await LeerJson(await cliente.PostAsJsonAsync("envios", venta), HttpStatusCode.Created);
        Assert.Equal(1000001, envio.GetProperty("numeroRemesa").GetInt32());
    }

    [Fact]
    public async Task RechazaCredencialesIncorrectas()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);

        await VerificarError(await cliente.PostAsJsonAsync("autenticacion/login",
            new { usuario = "operador", contrasena = "Incorrecta.2026!" }), HttpStatusCode.Unauthorized);
    }

    public enum EstadoToken { Ausente, MalFormado, FirmaInvalida, Expirado }

    [Theory]
    [InlineData(EstadoToken.Ausente)]
    [InlineData(EstadoToken.MalFormado)]
    [InlineData(EstadoToken.FirmaInvalida)]
    [InlineData(EstadoToken.Expirado)]
    public async Task ExigeJwtValidoEnTodosLosEndpointsProtegidos(EstadoToken estado)
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);
        var tokenValido = cliente.DefaultRequestHeaders.Authorization!.Parameter!;
        var token = estado switch
        {
            EstadoToken.Ausente => null,
            EstadoToken.MalFormado => "token.invalido",
            EstadoToken.FirmaInvalida or EstadoToken.Expirado => CrearTokenDePrueba(api, tokenValido, estado),
            _ => throw new ArgumentOutOfRangeException(nameof(estado))
        };
        cliente.DefaultRequestHeaders.Authorization = token is null ? null : new AuthenticationHeaderValue("Bearer", token);

        foreach (var ruta in new[] { "ciudades", "parametros", "envios/1000001", "envios/1000001/guia",
                     "envios/1000001/factura", "reportes/ventas", "salud" })
            await VerificarRechazoJwt(await cliente.GetAsync(ruta));

        await VerificarRechazoJwt(await cliente.PostAsJsonAsync("envios/cotizar", venta.Paquete));
        await VerificarRechazoJwt(await cliente.PostAsJsonAsync("envios", venta));

        static async Task VerificarRechazoJwt(HttpResponseMessage respuesta)
        {
            var solicitud = respuesta.RequestMessage!;
            Assert.True(respuesta.StatusCode == HttpStatusCode.Unauthorized,
                $"{solicitud.Method} {solicitud.RequestUri} devolvió {(int)respuesta.StatusCode} en lugar de 401.");
            Assert.Contains(respuesta.Headers.WwwAuthenticate, desafio => desafio.Scheme == "Bearer");
            await VerificarError(respuesta, HttpStatusCode.Unauthorized);
        }
    }

    [Fact]
    public async Task RechazaVolumenDe1_21MetrosCubicosAlCotizarYRegistrarSinGuardarLaVenta()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);
        var paquete = new Paquete(Largo: 1.21m, Ancho: 1m, Alto: 1m);

        await VerificarError(await cliente.PostAsJsonAsync("envios/cotizar", paquete),
            HttpStatusCode.UnprocessableEntity);
        await VerificarError(await cliente.PostAsJsonAsync("envios", venta with { Paquete = paquete }),
            HttpStatusCode.UnprocessableEntity);
        Assert.Empty((await LeerJson(await cliente.GetAsync("reportes/ventas"))).EnumerateArray());
    }

    [Fact]
    public async Task RechazaSolicitudesInvalidasYGeneraRemesasConsecutivasInclusoEnParalelo()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);
        var invalida = venta with { Remitente = venta.Remitente with { PrimerNombre = "Ana123" } };

        var validacion = await VerificarError(await cliente.PostAsJsonAsync("envios", invalida), HttpStatusCode.BadRequest);
        Assert.Contains(validacion.GetProperty("errors").EnumerateObject(),
            campo => campo.Name == "remitente.primerNombre"
                && campo.Value.GetArrayLength() > 0);
        foreach (var paquete in new[] { new Paquete(ValorDeclarado: 1_500_001m), new Paquete(1.5m, 1m, 0.9m) })
        {
            await VerificarError(await cliente.PostAsJsonAsync("envios", venta with { Paquete = paquete }),
                HttpStatusCode.UnprocessableEntity);
        }
        await VerificarError(await cliente.GetAsync("envios/1000001"), HttpStatusCode.NotFound);
        Assert.Empty((await LeerJson(await cliente.GetAsync("reportes/ventas"))).EnumerateArray());

        const int cantidad = 5;
        var registros = await Task.WhenAll(Enumerable.Range(0, cantidad).Select(async i =>
        {
            var remitente = venta.Remitente with { NumeroDocumento = (10000000 + i).ToString() };
            var respuesta = await cliente.PostAsJsonAsync("envios", venta with { Remitente = remitente });
            var envio = await LeerJson(respuesta, HttpStatusCode.Created);
            Assert.Equal(54_085.50m, Total(envio));
            return envio.GetProperty("numeroRemesa").GetInt32();
        }));

        Assert.Equal(Enumerable.Range(1000001, cantidad), registros.Order());
        var reporte = await LeerJson(await cliente.GetAsync("reportes/ventas"));
        Assert.Equal(registros.Order(), reporte.EnumerateArray().Select(f => f.GetProperty("numeroRemesa").GetInt32()).Order());
    }

    [Fact]
    public async Task AjustaLosRangosAlCambiarSoloElValorDeclaradoMaximoSinAlterarFacturasPrevias()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using var api = baseDatos.CrearApi();
        using var cliente = CrearCliente(api);
        var venta = await PrepararVenta(cliente);
        var paquete = venta.Paquete with { ValorDeclarado = 1_800_000m };

        await baseDatos.CambiarParametroAsync("ValorDeclaradoMaximo", 2_000_000m);
        var ampliados = await LeerJson(await cliente.GetAsync("parametros"));
        Assert.Equal(2_000_000m, ampliados.GetProperty("valorDeclaradoMaximo").GetDecimal());
        var rangos = ampliados.GetProperty("rangos");
        Assert.Equal(5, rangos.GetArrayLength());
        Assert.Equal(2_000_000m, rangos[4].GetProperty("hasta").GetDecimal());
        Assert.Equal(4m, rangos[4].GetProperty("porcentaje").GetDecimal());

        var estandar = await LeerJson(await cliente.PostAsJsonAsync("envios/cotizar", venta.Paquete));
        Assert.Equal(54_085.50m, estandar.GetProperty("total").GetDecimal());
        var cotizacion = await LeerJson(await cliente.PostAsJsonAsync("envios/cotizar", paquete));
        Assert.Equal(4m, cotizacion.GetProperty("porcentajeRecargo").GetDecimal());
        Assert.Equal(55_692m, cotizacion.GetProperty("total").GetDecimal());
        var confirmada = venta with { Paquete = paquete, TotalEsperado = 55_692m };
        var envio = await LeerJson(await cliente.PostAsJsonAsync("envios", confirmada), HttpStatusCode.Created);
        Assert.Equal(4m, envio.GetProperty("liquidacion").GetProperty("porcentajeRecargo").GetDecimal());
        Assert.Equal(55_692m, Total(envio));

        await baseDatos.CambiarParametroAsync("ValorDeclaradoMaximo", 600_000m);
        var reducidos = await LeerJson(await cliente.GetAsync("parametros"));
        Assert.Equal(600_000m, reducidos.GetProperty("valorDeclaradoMaximo").GetDecimal());
        rangos = reducidos.GetProperty("rangos");
        Assert.Equal(3, rangos.GetArrayLength());
        Assert.Equal(600_000m, rangos[2].GetProperty("hasta").GetDecimal());
        Assert.Equal(2.5m, rangos[2].GetProperty("porcentaje").GetDecimal());
        var excedido = paquete with { ValorDeclarado = 600_000.01m };
        await VerificarError(await cliente.PostAsJsonAsync("envios/cotizar", excedido),
            HttpStatusCode.UnprocessableEntity);
        await VerificarError(await cliente.PostAsJsonAsync("envios", venta with { Paquete = excedido }),
            HttpStatusCode.UnprocessableEntity);

        var remesa = envio.GetProperty("numeroRemesa").GetInt64();
        var factura = await LeerJson(await cliente.GetAsync($"envios/{remesa}/factura"));
        Assert.Equal(55_692m, Total(factura));
    }

    [Fact]
    public async Task AplicaElNuevoPorcentajeEnVivoYTrasReiniciarSinModificarLaFacturaAnterior()
    {
        await using var baseDatos = new BaseDatosTemporal();
        long remesa;
        Paquete paquete;
        await using (var api = baseDatos.CrearApi())
        {
            using var cliente = CrearCliente(api);
            var venta = await PrepararVenta(cliente);
            paquete = venta.Paquete;
            var envio = await LeerJson(await cliente.PostAsJsonAsync("envios", venta), HttpStatusCode.Created);
            remesa = envio.GetProperty("numeroRemesa").GetInt64();
            Assert.Equal(1m, envio.GetProperty("liquidacion").GetProperty("porcentajeRecargo").GetDecimal());
            Assert.Equal(54_085.50m, Total(envio));

            await baseDatos.CambiarPorcentajeRangoAsync(idRango: 1, porcentaje: 2m);
            await VerificarNuevoRecargo(cliente);
        }

        await using var reinicio = baseDatos.CrearApi();
        using var nuevoCliente = CrearCliente(reinicio);
        await IniciarSesion(nuevoCliente);
        await VerificarNuevoRecargo(nuevoCliente);

        var factura = await LeerJson(await nuevoCliente.GetAsync($"envios/{remesa}/factura"));
        Assert.Equal(1m, factura.GetProperty("liquidacion").GetProperty("porcentajeRecargo").GetDecimal());
        Assert.Equal(54_085.50m, Total(factura));

        async Task VerificarNuevoRecargo(HttpClient cliente)
        {
            var parametros = await LeerJson(await cliente.GetAsync("parametros"));
            Assert.Equal(2m, parametros.GetProperty("rangos")[0].GetProperty("porcentaje").GetDecimal());
            var cotizacion = await LeerJson(await cliente.PostAsJsonAsync("envios/cotizar", paquete));
            Assert.Equal(2m, cotizacion.GetProperty("porcentajeRecargo").GetDecimal());
            Assert.Equal(900m, cotizacion.GetProperty("recargo").GetDecimal());
            Assert.Equal(54_621m, cotizacion.GetProperty("total").GetDecimal());
        }
    }

    [Fact]
    public async Task ReflejaCambiosEnVivoYConservaTarifaFacturaYConsecutivoAlReiniciar()
    {
        await using var baseDatos = new BaseDatosTemporal();
        await using (var api = baseDatos.CrearApi())
        {
            using var cliente = CrearCliente(api);
            var venta = await PrepararVenta(cliente);
            var cotizacion = await LeerJson(await cliente.PostAsJsonAsync("envios/cotizar", venta.Paquete));
            Assert.Equal(54_085.50m, cotizacion.GetProperty("total").GetDecimal());

            var confirmada = venta with { TotalEsperado = 54_085.50m };
            var envio = await LeerJson(await cliente.PostAsJsonAsync("envios", confirmada), HttpStatusCode.Created);
            Assert.Equal(1000001, envio.GetProperty("numeroRemesa").GetInt32());
            Assert.Equal(54_085.50m, Total(envio));
            var detalle = await LeerJson(await cliente.GetAsync("envios/1000001"));
            var guia = await LeerJson(await cliente.GetAsync("envios/1000001/guia"));
            Assert.Equal(1000001, detalle.GetProperty("numeroRemesa").GetInt32());
            Assert.Equal(1000001, guia.GetProperty("numeroRemesa").GetInt32());
            Assert.Equal("María", guia.GetProperty("remitente").GetProperty("primerNombre").GetString());

            await baseDatos.CambiarParametroAsync("TarifaBase", 50_000m);
            var actualizada = await LeerJson(await cliente.PostAsJsonAsync("envios/cotizar", venta.Paquete));
            Assert.Equal(60_095m, actualizada.GetProperty("total").GetDecimal());
            var conflicto = await VerificarError(await cliente.PostAsJsonAsync("envios", confirmada), HttpStatusCode.Conflict);
            Assert.Equal(60_095m, conflicto.GetProperty("totalActual").GetDecimal());
        }

        await using var reinicio = baseDatos.CrearApi();
        using var nuevoCliente = CrearCliente(reinicio);
        var nuevaVenta = await PrepararVenta(nuevoCliente);
        var parametros = await LeerJson(await nuevoCliente.GetAsync("parametros"));
        Assert.Equal(50_000m, parametros.GetProperty("tarifaBase").GetDecimal());

        var factura = await LeerJson(await nuevoCliente.GetAsync("envios/1000001/factura"));
        Assert.Equal(1000001, factura.GetProperty("numeroRemesa").GetInt32());
        Assert.Equal("María", factura.GetProperty("titular").GetProperty("primerNombre").GetString());
        Assert.Equal(54_085.50m, Total(factura));

        var siguiente = await LeerJson(await nuevoCliente.PostAsJsonAsync("envios", nuevaVenta), HttpStatusCode.Created);
        Assert.Equal(1000002, siguiente.GetProperty("numeroRemesa").GetInt32());
        Assert.Equal(60_095m, Total(siguiente));
    }

    private static HttpClient CrearCliente(WebApplicationFactory<Program> api) =>
        api.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost/api/v1/"),
            AllowAutoRedirect = false
        });

    private static async Task IniciarSesion(HttpClient cliente)
    {
        var sesion = await LeerJson(await cliente.PostAsJsonAsync("autenticacion/login",
            new { usuario = "operador", contrasena = BaseDatosTemporal.ContrasenaOperador }));
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
            sesion.GetProperty("token").GetString());
    }

    private static async Task<Venta> PrepararVenta(HttpClient cliente)
    {
        await IniciarSesion(cliente);
        var ciudades = (await LeerJson(await cliente.GetAsync("ciudades"))).EnumerateArray().ToArray();
        Assert.True(ciudades.Length >= 32);
        Assert.Equal(ciudades.Length, ciudades.Select(c => c.GetProperty("nombre").GetString()).Distinct().Count());

        return new Venta(
            new Persona("María", ciudades[0].GetProperty("idCiudad").GetInt32(), "12345678"),
            new Persona("Juan", ciudades[1].GetProperty("idCiudad").GetInt32(), "87654321"),
            new Paquete());
    }

    private static string CrearTokenDePrueba(WebApplicationFactory<Program> api, string tokenValido, EstadoToken estado)
    {
        var parametros = api.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme).TokenValidationParameters;
        var manejador = new JwtSecurityTokenHandler();
        var contenido = manejador.ReadJwtToken(tokenValido).Payload;
        var clave = parametros.IssuerSigningKey;

        // Partimos de una sesión aceptada por la API y variamos solo la vigencia o la clave de firma.
        if (estado == EstadoToken.Expirado)
        {
            var emision = DateTimeOffset.UtcNow.AddHours(-2);
            contenido[JwtRegisteredClaimNames.Iat] = emision.ToUnixTimeSeconds();
            contenido[JwtRegisteredClaimNames.Nbf] = emision.ToUnixTimeSeconds();
            contenido[JwtRegisteredClaimNames.Exp] = emision.AddMinutes(30).ToUnixTimeSeconds();
        }
        else
        {
            clave = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        }

        var cabecera = new JwtHeader(new SigningCredentials(clave, SecurityAlgorithms.HmacSha256));
        return manejador.WriteToken(new JwtSecurityToken(cabecera, contenido));
    }

    private static decimal Total(JsonElement envio) => envio.GetProperty("liquidacion").GetProperty("total").GetDecimal();

    private static async Task<JsonElement> LeerJson(HttpResponseMessage respuesta, HttpStatusCode estado = HttpStatusCode.OK)
    {
        using (respuesta)
        {
            Assert.Equal(estado, respuesta.StatusCode);
            Assert.Equal("application/json", respuesta.Content.Headers.ContentType?.MediaType);
            var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
            VerificarRespuestaGeneral(cuerpo, exitosa: true);
            var resultado = cuerpo.GetProperty("resultado");
            if (estado == HttpStatusCode.Created)
            {
                var remesa = resultado.GetProperty("numeroRemesa").GetInt64();
                Assert.EndsWith($"/api/v1/envios/{remesa}", respuesta.Headers.Location?.ToString());
            }
            return resultado;
        }
    }

    private static async Task<JsonElement> VerificarError(HttpResponseMessage respuesta, HttpStatusCode estado)
    {
        using (respuesta)
        {
            Assert.Equal(estado, respuesta.StatusCode);
            Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
            var error = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
            VerificarProblema(error, estado);
            return error;
        }
    }

    private static void VerificarCampoInvalido(JsonElement problema, string ruta, string mensaje)
    {
        VerificarProblema(problema, HttpStatusCode.BadRequest);
        Assert.Equal("Solicitud inválida", problema.GetProperty("title").GetString());
        Assert.Equal("Revise los campos indicados.", problema.GetProperty("mensaje").GetString());
        var campo = Assert.Single(problema.GetProperty("errors").EnumerateObject());
        Assert.Equal(ruta, campo.Name);
        Assert.Equal(mensaje, Assert.Single(campo.Value.EnumerateArray()).GetString());
        Assert.Equal(mensaje, Assert.Single(problema.GetProperty("errores").EnumerateArray()).GetString());
    }

    private static void VerificarProblema(JsonElement error, HttpStatusCode estado)
    {
        VerificarRespuestaGeneral(error, exitosa: false);
        Assert.Equal((int)estado, error.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("title").GetString()));
    }

    private static void VerificarRespuestaGeneral(JsonElement cuerpo, bool exitosa)
    {
        Assert.Equal(exitosa, cuerpo.GetProperty("operacionExitosa").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(cuerpo.GetProperty("mensaje").GetString()));
        var errores = cuerpo.GetProperty("errores").EnumerateArray().ToArray();
        var resultado = cuerpo.GetProperty("resultado");
        if (exitosa)
        {
            Assert.Empty(errores);
            Assert.NotEqual(JsonValueKind.Null, resultado.ValueKind);
            if (resultado.ValueKind == JsonValueKind.Object)
                Assert.False(resultado.TryGetProperty("operacionExitosa", out _));
        }
        else
        {
            Assert.NotEmpty(errores);
            Assert.All(errores, error => Assert.False(string.IsNullOrWhiteSpace(error.GetString())));
            Assert.Equal(JsonValueKind.Null, resultado.ValueKind);
        }
    }
}
