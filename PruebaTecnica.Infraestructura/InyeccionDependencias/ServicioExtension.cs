using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Infraestructura.Adaptadores;
using PruebaTecnica.Infraestructura.Configuracion;
using PruebaTecnica.Infraestructura.Interfaces;
using PruebaTecnica.Infraestructura.Servicios;
using PruebaTecnica.Infraestructura.Envoltorios;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;
using PruebaTecnica.Infraestructura.Persistencia.DatosIniciales;
using PruebaTecnica.Infraestructura.Seguridad;

namespace PruebaTecnica.Infraestructura.InyeccionDependencias;

/// <summary>Registro de los servicios de la capa de infraestructura.</summary>
public static class ServicioExtension
{
    /// <summary>
    /// Registra el contexto de MySQL, los repositorios, la unidad de trabajo y los servicios de inicialización y
    /// contraseñas.
    /// </summary>
    public static IServiceCollection AgregarCapaInfraestructura(this IServiceCollection servicios)
    {
        servicios.AddDbContext<LogisticaContexto>((proveedor, opciones) =>
        {
            var configuracion = proveedor.GetRequiredService<IConfiguration>();
            opciones.UseMySQL(ConfiguracionInfraestructura.ObtenerConexion(configuracion));
        });
        servicios.AddScoped<CargaInicial>();
        servicios.AddScoped<IServicioInicializacion, ServicioInicializacion>();
        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        servicios.AddScoped<IUsuarioRepositorio, RepositorioUsuario>();
        servicios.AddScoped<ICiudadRepositorio, RepositorioCiudad>();
        servicios.AddScoped<IParametroRepositorio, RepositorioParametro>();
        servicios.AddScoped<IEnvioRepositorio, RepositorioEnvio>();
        servicios.AddScoped<IConsecutivoRepositorio, RepositorioConsecutivo>();
        servicios.AddSingleton<IServicioContrasena, ServicioContrasenaArgon2>();
        return servicios;
    }
}
