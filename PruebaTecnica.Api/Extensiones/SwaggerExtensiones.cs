using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.OpenApi;
using PruebaTecnica.Api.Constantes;
using PruebaTecnica.Aplicacion.DTOs.Autenticacion;
using PruebaTecnica.Aplicacion.DTOs.Envios;
using PruebaTecnica.Aplicacion.Envoltorios;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PruebaTecnica.Api.Extensiones;

/// <summary>Configuración de la documentación interactiva de la API.</summary>
public static class SwaggerExtensiones
{
    /// <summary>Registra Swagger con la descripción de la API y la autenticación con token.</summary>
    public static IServiceCollection AgregarSwaggerConJwt(this IServiceCollection servicios)
    {
        return servicios.AddSwaggerGen(opciones =>
        {
            opciones.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Logística de envíos",
                Version = "v1",
                Description = "Inicia sesión en /api/v1/autenticacion/login. Copia el valor de resultado.token y pégalo en Authorize. " +
                              "Cada respuesta incluye operacionExitosa, mensaje, errores y resultado. " +
                              "Las dimensiones se expresan en metros, el peso en kilogramos y los importes en COP."
            });
            opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Ingresa únicamente el token JWT, sin el prefijo Bearer."
            });
            opciones.SchemaFilter<EsquemaRespuestaGeneral>();
            opciones.OperationFilter<DocumentarOperacion>();
        });
    }
}

/// <summary>Ajusta en Swagger el esquema de la respuesta común.</summary>
internal sealed class EsquemaRespuestaGeneral : ISchemaFilter
{
    /// <summary>Marca como obligatorios los campos comunes de la respuesta.</summary>
    public void Apply(IOpenApiSchema definicion, SchemaFilterContext contexto)
    {
        var tipo = contexto.Type;
        if (definicion is not OpenApiSchema esquema || !tipo.IsGenericType ||
            tipo.GetGenericTypeDefinition() != typeof(RespuestaGeneral<>))
            return;

        esquema.Required = new HashSet<string> { "operacionExitosa", "mensaje", "errores", "resultado" };
        // El esquema de error se combina con ProblemDetails y admite extensiones como errors y totalActual.
        if (tipo == typeof(RespuestaGeneral<object>))
            esquema.AdditionalPropertiesAllowed = true;
    }
}

/// <summary>Documenta en Swagger la seguridad, los errores y los ejemplos de cada operación.</summary>
internal sealed class DocumentarOperacion(IHostEnvironment entorno) : IOperationFilter
{
    /// <summary>Agrega las respuestas de error posibles y un ejemplo de solicitud según el tipo de operación.</summary>
    public void Apply(OpenApiOperation operacion, OperationFilterContext contexto)
    {
        var metadatos = contexto.ApiDescription.ActionDescriptor.EndpointMetadata;
        var protegida = metadatos.OfType<IAuthorizeData>().Any() && !metadatos.OfType<IAllowAnonymous>().Any();
        var parametros = contexto.ApiDescription.ParameterDescriptions;
        var solicitud = parametros.FirstOrDefault(p => p.Source == BindingSource.Body)?.Type;
        var problema = contexto.SchemaGenerator.GenerateSchema(typeof(ProblemDetails), contexto.SchemaRepository);
        var respuesta = contexto.SchemaGenerator.GenerateSchema(typeof(RespuestaGeneral<object>), contexto.SchemaRepository);

        if (protegida)
        {
            operacion.Security = [new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", contexto.Document)] = []
            }];
            Error(401, "Autenticación requerida", "El token está ausente, es inválido o ha expirado.");
            Error(403, "Acceso denegado", "El usuario no tiene permisos para esta operación.");
        }

        if (parametros.Any(p => p.Source == BindingSource.Path))
            Error(404, MensajesError.RemesaNoEncontrada, "No existe un envío con el número de remesa indicado.");

        if (solicitud is not null)
        {
            Error(400, MensajesError.SolicitudInvalida, MensajesError.RevisarCampos);
            if (solicitud == typeof(AutenticarUsuarioSolicitud))
                Error(401, MensajesError.CredencialesInvalidas, "El usuario o la contraseña son incorrectos.");
            if (solicitud == typeof(RegistrarEnvioSolicitud) || solicitud == typeof(PaqueteSolicitud))
                Error(422, MensajesError.EnvioRechazado, "El volumen del paquete supera el máximo permitido.");
            if (solicitud == typeof(RegistrarEnvioSolicitud))
                Error(409, MensajesError.TarifaModificada, "Vuelve a cotizar el envío y confirma el nuevo total.");

            if (operacion.RequestBody?.Content?.TryGetValue("application/json", out var contenido) == true)
                contenido.Example = JsonSerializer.SerializeToNode(EjemploSolicitud(solicitud));
        }
        Error(500, MensajesError.ErrorInterno, "No fue posible completar la operación.");

        void Error(int status, string title, string detail)
        {
            var ejemplo = new ProblemDetails { Type = "about:blank", Title = title, Status = status, Detail = detail };
            var esquema = new OpenApiSchema { Type = JsonSchemaType.Object, AllOf = [problema, respuesta] };
            if (status == 400)
            {
                var campo = solicitud == typeof(AutenticarUsuarioSolicitud) ? "usuario" : "peso";
                var ruta = solicitud == typeof(RegistrarEnvioSolicitud) ? $"paquete.{campo}" : campo;
                var errores = new Dictionary<string, string[]> { [ruta] = [ValidacionExtensiones.MensajeDeFormato(campo)] };
                ejemplo.Extensions["errors"] = errores;
                esquema.Properties = new Dictionary<string, IOpenApiSchema>
                {
                    ["errors"] = contexto.SchemaGenerator.GenerateSchema(errores.GetType(), contexto.SchemaRepository)
                };
            }
            if (status == 409)
            {
                ejemplo.Extensions["totalActual"] = 60095m;
                esquema.Properties = new Dictionary<string, IOpenApiSchema>
                {
                    ["totalActual"] = contexto.SchemaGenerator.GenerateSchema(typeof(decimal), contexto.SchemaRepository)
                };
            }
            ejemplo.IncluirRespuestaGeneral();
            operacion.Responses ??= new OpenApiResponses();
            operacion.Responses[status.ToString()] = new OpenApiResponse
            {
                Description = title,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/problem+json"] = new()
                    {
                        Schema = esquema,
                        Example = JsonSerializer.SerializeToNode(ejemplo)
                    }
                }
            };
        }
    }

    /// <summary>
    /// Devuelve el ejemplo de la solicitud. El ejemplo de inicio de sesión se muestra en Development.
    /// </summary>
    private object? EjemploSolicitud(Type solicitud)
    {
        if (solicitud == typeof(AutenticarUsuarioSolicitud) && entorno.IsDevelopment())
            return new { usuario = "operador", contrasena = "<contraseña del operador>" };

        var paquete = new { largo = 0.4m, ancho = 0.3m, alto = 0.2m, peso = 4m, valorDeclarado = 80000m };
        if (solicitud == typeof(PaqueteSolicitud)) return paquete;
        if (solicitud != typeof(RegistrarEnvioSolicitud)) return null;

        return new
        {
            remitente = new
            {
                tipoDocumento = "CC", numeroDocumento = "12345678", primerNombre = "María",
                primerApellido = "Muñoz", idCiudad = 11001, direccion = "Calle 24 # 5-68", telefono = "3112345678"
            },
            destinatario = new
            {
                tipoDocumento = "CC", numeroDocumento = "87654321", primerNombre = "Juan",
                primerApellido = "Pérez", idCiudad = 5001, direccion = "Carrera 48 # 21-10", telefono = "3001234567"
            },
            paquete,
            totalEsperado = 54085.50m
        };
    }
}
