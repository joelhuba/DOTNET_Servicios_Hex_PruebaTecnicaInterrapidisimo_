using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PruebaTecnica.Api.Excepciones;

namespace PruebaTecnica.Api.Configuraciones;

/// <summary>Opciones validadas para emitir y comprobar los tokens JWT.</summary>
internal sealed record ConfiguracionJwt(string Emisor, string Audiencia, int Minutos, SymmetricSecurityKey Clave)
{
    /// <summary>
    /// Lee la sección Jwt y detiene el arranque si no es válida. En desarrollo genera una clave temporal si no
    /// hay una configurada.
    /// </summary>
    /// <param name="configuracion">Configuración de la aplicación.</param>
    /// <param name="entorno">Entorno de ejecución.</param>
    /// <returns>Opciones listas para usar.</returns>
    /// <exception cref="VariableApiNoConfigurada">
    /// Falta un valor, la duración no es válida o la clave tiene menos de 32 bytes.
    /// </exception>
    public static ConfiguracionJwt Leer(IConfiguration configuracion, IHostEnvironment entorno)
    {
        var seccion = configuracion.GetRequiredSection("Jwt");
        var emisor = seccion["Emisor"];
        var audiencia = seccion["Audiencia"];

        if (string.IsNullOrWhiteSpace(emisor) || string.IsNullOrWhiteSpace(audiencia))
            throw new VariableApiNoConfigurada("Configure Jwt:Emisor y Jwt:Audiencia.");

        if (!int.TryParse(seccion["Minutos"], out var minutos) || minutos <= 0)
            throw new VariableApiNoConfigurada("Jwt:Minutos debe ser un entero positivo.");

        var secreto = seccion["Clave"];
        byte[] clave;
        if (string.IsNullOrWhiteSpace(secreto) && entorno.IsDevelopment())
            clave = RandomNumberGenerator.GetBytes(32);
        else if (string.IsNullOrWhiteSpace(secreto) || Encoding.UTF8.GetByteCount(secreto) < 32)
            throw new VariableApiNoConfigurada("Configure Jwt:Clave con al menos 32 bytes.");
        else
            clave = Encoding.UTF8.GetBytes(secreto);

        return new ConfiguracionJwt(emisor, audiencia, minutos, new SymmetricSecurityKey(clave));
    }
}
