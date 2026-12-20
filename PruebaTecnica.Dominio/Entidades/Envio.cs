using PruebaTecnica.Dominio.ObjetosDeValor;

namespace PruebaTecnica.Dominio.Entidades;

/// <summary>Conserva los datos y la liquidación de la venta tal como fueron confirmados.</summary>
public sealed class Envio
{
    public required long NumeroRemesa { get; init; }
    public required DateTimeOffset FechaRegistro { get; init; }
    public required int IdUsuario { get; init; }
    public required Participante Remitente { get; init; }
    public required Participante Destinatario { get; init; }
    public required Dimensiones Dimensiones { get; init; }
    public required decimal Peso { get; init; }
    public required decimal ValorDeclarado { get; init; }
    public required decimal TarifaBase { get; init; }
    public required decimal PesoBase { get; init; }
    public required decimal ValorKiloAdicional { get; init; }
    public required Liquidacion Liquidacion { get; init; }

    /// <summary>Genera la factura con los importes guardados en la venta. El titular es siempre el remitente.</summary>
    public Factura GenerarFactura() => new(NumeroRemesa, FechaRegistro, Remitente, Liquidacion);
}
