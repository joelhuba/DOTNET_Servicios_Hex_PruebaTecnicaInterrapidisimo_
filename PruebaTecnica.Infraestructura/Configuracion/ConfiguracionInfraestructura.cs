using Microsoft.Extensions.Configuration;
using PruebaTecnica.Infraestructura.Excepciones;

namespace PruebaTecnica.Infraestructura.Configuracion;

/// <summary>Lectura de la configuración de la capa de infraestructura.</summary>
internal static class ConfiguracionInfraestructura
{
    /// <summary>Obtiene la cadena de conexión ConnectionStrings:Logistica.</summary>
    /// <param name="configuracion">Configuración de la aplicación.</param>
    /// <returns>Cadena de conexión a MySQL.</returns>
    /// <exception cref="ExcepcionInfraestructura">La cadena no está configurada.</exception>
    public static string ObtenerConexion(IConfiguration configuracion)
    {
        var conexion = configuracion.GetConnectionString("Logistica");
        if (string.IsNullOrWhiteSpace(conexion))
            throw new ExcepcionInfraestructura("Falta la cadena ConnectionStrings:Logistica.");
        return conexion;
    }
}
