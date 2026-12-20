using PruebaTecnica.Aplicacion.CasoDeUso.Autenticacion;
using PruebaTecnica.Aplicacion.DTOs.Autenticacion;

namespace PruebaTecnica.Test.Aplicacion.Validaciones;

public sealed class ValidacionAutenticacionPruebas
{
    [Theory]
    [InlineData("operador", "abc123", true)]
    [InlineData(" ", "abc123", false)]
    [InlineData("operador", "", false)]
    [InlineData(null, null, false)]
    public void RequiereUsuarioYContrasena(string? usuario, string? contrasena, bool esValido)
    {
        var validador = new AutenticarUsuarioSolicitudValidador();
        var resultado = validador.Validate(new AutenticarUsuarioSolicitud(usuario!, contrasena!));
        Assert.Equal(esValido, resultado.IsValid);
    }
}
