using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Api.Seguridad;
using PruebaTecnica.Aplicacion.Puertos;

namespace PruebaTecnica.Api.Extensiones;

/// <summary>Configuración de la autenticación con JWT.</summary>
public static class JwtExtensiones
{
    /// <summary>Registra la emisión y la validación de tokens, y define las respuestas 401 y 403.</summary>
    public static IServiceCollection AgregarSeguridadJwt(
        this IServiceCollection servicios, IConfiguration configuracion, IHostEnvironment entorno)
    {
        var jwt = ConfiguracionJwt.Leer(configuracion, entorno);
        servicios.AddSingleton(jwt);
        servicios.AddSingleton<IServicioTokenJwt, ServicioTokenJwt>();
        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opciones =>
        {
            opciones.MapInboundClaims = false;
            opciones.IncludeErrorDetails = false;
            opciones.TokenValidationParameters = new TokenValidationParameters
            {
                RequireSignedTokens = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = jwt.Clave,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = true,
                ValidIssuer = jwt.Emisor,
                ValidateAudience = true,
                ValidAudience = jwt.Audiencia,
                IgnoreTrailingSlashWhenValidatingAudience = false,
                RequireExpirationTime = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                NameClaimType = JwtRegisteredClaimNames.Name
            };
            opciones.Events = new JwtBearerEvents
            {
                OnTokenValidated = contexto =>
                {
                    var identificador = contexto.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
                    if (!int.TryParse(identificador, out var idUsuario) || idUsuario <= 0)
                        contexto.Fail("El token no identifica un usuario válido.");

                    return Task.CompletedTask;
                },
                OnChallenge = contexto =>
                {
                    contexto.HandleResponse();
                    contexto.Response.Headers.WWWAuthenticate = JwtBearerDefaults.AuthenticationScheme;
                    return Results.Problem(
                        statusCode: StatusCodes.Status401Unauthorized,
                        title: "Autenticación requerida",
                        detail: "El token está ausente, es inválido o ha expirado."
                    ).ExecuteAsync(contexto.HttpContext);
                },
                OnForbidden = contexto => Results.Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Acceso denegado",
                    detail: "El usuario no cuenta con permiso para esta operación."
                ).ExecuteAsync(contexto.HttpContext)
            };
        });

        return servicios.AddAuthorization();
    }
}
