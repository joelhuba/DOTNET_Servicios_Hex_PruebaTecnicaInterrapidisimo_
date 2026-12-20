namespace PruebaTecnica.Aplicacion.Puertos;

/// <summary>Puerto de salida para proteger y verificar contraseñas.</summary>
public interface IServicioContrasena
{
    /// <summary>Genera una sal aleatoria y calcula el hash de la contraseña.</summary>
    (byte[] Hash, byte[] Sal) CrearHash(string contrasena);

    /// <summary>Comprueba si la contraseña corresponde al hash y la sal guardados.</summary>
    bool Verificar(string contrasena, byte[] hash, byte[] sal);
}
