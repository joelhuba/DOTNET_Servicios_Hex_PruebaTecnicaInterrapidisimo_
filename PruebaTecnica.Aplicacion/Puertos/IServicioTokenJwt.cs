using PruebaTecnica.Aplicacion.DTOs.Autenticacion;

namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida para emitir tokens de acceso.</summary>
public interface IServicioTokenJwt
{
    /// <summary>Genera un token firmado para el usuario indicado.</summary>
    AutenticacionRespuesta Generar(int idUsuario, string usuario);
}
