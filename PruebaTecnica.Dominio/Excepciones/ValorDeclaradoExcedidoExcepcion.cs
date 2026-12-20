namespace PruebaTecnica.Dominio.Excepciones;

/// <summary>Se lanza cuando el valor declarado supera el máximo parametrizado y bloquea la venta.</summary>
public sealed class ValorDeclaradoExcedidoExcepcion(decimal maximo)
    : ExcepcionDominio($"El valor declarado supera el máximo permitido de {maximo:G29} COP.");
