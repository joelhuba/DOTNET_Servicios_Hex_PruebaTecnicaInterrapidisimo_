using PruebaTecnica.Dominio.Enumeraciones;
using PruebaTecnica.Dominio.Excepciones;

namespace PruebaTecnica.Dominio.ObjetosDeValor;

/// <summary>Documento de identidad cuyo número es coherente con su tipo.</summary>
public sealed record Documento(TipoDocumento Tipo, string Numero)
{
    public string Numero { get; } = EsValido(Tipo, Numero)
        ? Numero
        : throw new ExcepcionDominio("El número de documento no corresponde al tipo seleccionado.");

    public TipoDocumento Tipo { get; } = Tipo;

    /// <summary>
    /// Comprueba el formato del número: solo dígitos para CC, CE y NIT; letras y dígitos para pasaporte.
    /// </summary>
    public static bool EsValido(TipoDocumento tipo, string? numero) =>
        !string.IsNullOrEmpty(numero) && tipo switch
        {
            TipoDocumento.CC or TipoDocumento.CE or TipoDocumento.NIT => numero.All(char.IsAsciiDigit),
            TipoDocumento.Pasaporte => numero.All(char.IsAsciiLetterOrDigit),
            _ => false
        };
}
