namespace PruebaTecnica.Dominio.Entidades;

/// <summary>El tramo empieza después del límite anterior y termina en Hasta, inclusive.</summary>
public sealed record RangoValorDeclarado(decimal Hasta, decimal Porcentaje);
