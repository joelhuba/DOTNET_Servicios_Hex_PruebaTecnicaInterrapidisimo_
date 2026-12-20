namespace PruebaTecnica.Dominio.Excepciones;

/// <summary>Se lanza cuando el volumen del paquete supera el máximo parametrizado y bloquea la venta.</summary>
public sealed class VolumenExcedidoExcepcion(decimal maximo)
    : ExcepcionDominio($"El volumen del paquete supera el máximo permitido de {maximo:G29} m³.");
