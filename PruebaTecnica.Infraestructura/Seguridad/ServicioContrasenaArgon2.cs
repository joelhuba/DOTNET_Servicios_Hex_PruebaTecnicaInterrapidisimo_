using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using PruebaTecnica.Aplicacion.Puertos;

namespace PruebaTecnica.Infraestructura.Seguridad;

/// <summary>Protege las contraseñas con Argon2id.</summary>
internal sealed class ServicioContrasenaArgon2 : IServicioContrasena
{
    /// <summary>Genera una sal aleatoria de 16 bytes y calcula el hash de la contraseña.</summary>
    public (byte[] Hash, byte[] Sal) CrearHash(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        return (Calcular(contrasena, sal), sal);
    }

    /// <summary>
    /// Recalcula el hash y lo compara en tiempo constante para no revelar información por la duración.
    /// </summary>
    public bool Verificar(string contrasena, byte[] hash, byte[] sal)
        => CryptographicOperations.FixedTimeEquals(Calcular(contrasena, sal), hash);

    /// <summary>Calcula un hash de 32 bytes con 64 MiB de memoria, 3 iteraciones y paralelismo de 2.</summary>
    private static byte[] Calcular(string contrasena, byte[] sal)
    {
        using var argon = new Argon2id(Encoding.UTF8.GetBytes(contrasena))
        {
            Salt = sal,
            DegreeOfParallelism = 2,
            Iterations = 3,
            MemorySize = 65536
        };
        return argon.GetBytes(32);
    }
}
