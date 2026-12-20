using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Aplicacion.DTOs.Autenticacion;
using PruebaTecnica.Aplicacion.Puertos;

namespace PruebaTecnica.Api.Seguridad;

/// <summary>Emite los tokens JWT de la aplicación.</summary>
internal sealed class ServicioTokenJwt(ConfiguracionJwt configuracion) : IServicioTokenJwt
{
    /// <summary>Genera un token firmado con HMAC-SHA256 que identifica al usuario y vence según Jwt:Minutos.</summary>
    public AutenticacionRespuesta Generar(int idUsuario, string usuario)
    {
        var ahora = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        var expiraEn = ahora.AddMinutes(configuracion.Minutos);

        var token = new JwtSecurityToken(
            issuer: configuracion.Emisor,
            audience: configuracion.Audiencia,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, idUsuario.ToString(CultureInfo.InvariantCulture)),
                new Claim(JwtRegisteredClaimNames.Name, usuario),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new Claim(JwtRegisteredClaimNames.Iat, ahora.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
                    ClaimValueTypes.Integer64)
            ],
            notBefore: ahora.UtcDateTime,
            expires: expiraEn.UtcDateTime,
            signingCredentials: new SigningCredentials(configuracion.Clave, SecurityAlgorithms.HmacSha256));

        return new AutenticacionRespuesta(new JwtSecurityTokenHandler().WriteToken(token), expiraEn, usuario);
    }
}
