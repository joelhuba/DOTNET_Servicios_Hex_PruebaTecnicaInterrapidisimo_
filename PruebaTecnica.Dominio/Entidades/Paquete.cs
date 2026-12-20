using PruebaTecnica.Dominio.Excepciones;
using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Dominio.Entidades;

/// <summary>
/// Paquete por enviar. Garantiza que el peso y el valor declarado sean positivos y que existan dimensiones.
/// </summary>
public sealed record Paquete(decimal Peso, Dimensiones Dimensiones, decimal ValorDeclarado)
{
    public decimal Peso { get; } = Peso > 0
        ? Peso
        : throw new ExcepcionDominio("El peso debe ser mayor que cero.");

    public Dimensiones Dimensiones { get; } = Dimensiones
        ?? throw new ExcepcionDominio("Las dimensiones del paquete son obligatorias.");

    public decimal ValorDeclarado { get; } = ValorDeclarado > 0
        ? ValorDeclarado
        : throw new ExcepcionDominio("El valor declarado debe ser mayor que cero.");
}
