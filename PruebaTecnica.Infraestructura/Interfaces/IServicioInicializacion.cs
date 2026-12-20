namespace PruebaTecnica.Infraestructura.Interfaces;

/// <summary>Prepara la base de datos al arrancar la API.</summary>
public interface IServicioInicializacion
{
    /// <summary>Aplica las migraciones pendientes y carga los datos iniciales que falten.</summary>
    Task InicializarAsync(CancellationToken cancelacion = default);
}
