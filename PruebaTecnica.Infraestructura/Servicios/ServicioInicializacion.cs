using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using PruebaTecnica.Infraestructura.Configuracion;
using PruebaTecnica.Infraestructura.Interfaces;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;
using PruebaTecnica.Infraestructura.Persistencia.DatosIniciales;

namespace PruebaTecnica.Infraestructura.Servicios;

/// <summary>Inicializa la base de datos de forma segura cuando arrancan varias réplicas de la API.</summary>
internal sealed class ServicioInicializacion(LogisticaContexto contexto, CargaInicial datos, IConfiguration configuracion)
    : IServicioInicializacion
{
    /// <summary>
    /// Obtiene un bloqueo en MySQL, crea la base y las tablas pendientes mediante migraciones y ejecuta la carga
    /// inicial.
    /// </summary>
    /// <param name="cancelacion">Token para cancelar la operación.</param>
    /// <exception cref="InvalidOperationException">
    /// Falta el nombre de la base o no se obtuvo el bloqueo en 30 segundos.
    /// </exception>
    public async Task InicializarAsync(CancellationToken cancelacion = default)
    {
        // El bloqueo cubre la creación del esquema y la carga inicial entre réplicas.
        // Se adquiere en una sesión sin catálogo porque la base puede no existir todavía.
        var opciones = new MySqlConnectionStringBuilder(ConfiguracionInfraestructura.ObtenerConexion(configuracion));
        var catalogo = opciones.Database;
        if (string.IsNullOrWhiteSpace(catalogo))
            throw new InvalidOperationException("Indique la base de datos MySQL en ConnectionStrings:Logistica.");

        opciones.Database = "";
        opciones.Pooling = false;
        await using var sesion = new MySqlConnection(opciones.ConnectionString);
        await sesion.OpenAsync(cancelacion);
        await using var bloqueo = sesion.CreateCommand();
        bloqueo.CommandText = "SELECT GET_LOCK(SHA2(CONCAT('Logistica:', LOWER(@base)), 256), 30)";
        bloqueo.CommandTimeout = 35;
        bloqueo.Parameters.AddWithValue("@base", catalogo);
        if (Convert.ToInt32(await bloqueo.ExecuteScalarAsync(cancelacion)) != 1)
            throw new InvalidOperationException("No se pudo obtener el bloqueo de inicialización de MySQL.");

        // Cerrar esta sesión dedicada libera el bloqueo incluso si hay una excepción.
        await contexto.Database.MigrateAsync(cancelacion);
        await datos.EjecutarAsync(configuracion["DatosIniciales:Contrasena"], cancelacion);
    }
}
