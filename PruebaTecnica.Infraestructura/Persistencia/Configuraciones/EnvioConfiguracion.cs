using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Infraestructura.Persistencia.Configuraciones;

/// <summary>Configuración de EF Core para las tablas Envios y Liquidaciones.</summary>
internal sealed class EnvioConfiguracion : IEntityTypeConfiguration<Envio>
{
    /// <summary>
    /// Define la clave, las relaciones, la precisión de los decimales y los datos que pertenecen al envío.
    /// </summary>
    public void Configure(EntityTypeBuilder<Envio> entidad)
    {
        entidad.HasKey(e => e.NumeroRemesa);
        entidad.Property(e => e.NumeroRemesa).ValueGeneratedNever();
        // MySQL no almacena el desplazamiento horario. La API conserva el instante en UTC.
        entidad.Property(e => e.FechaRegistro)
            .HasConversion(fecha => fecha.UtcDateTime,
                fecha => new DateTimeOffset(DateTime.SpecifyKind(fecha, DateTimeKind.Utc)))
            .HasColumnType("datetime(6)");
        entidad.HasOne<Usuario>().WithMany().HasForeignKey(e => e.IdUsuario).OnDelete(DeleteBehavior.Restrict);

        entidad.Property(e => e.Peso).HasPrecision(9, 3);
        entidad.Property(e => e.ValorDeclarado).HasPrecision(18, 2);
        entidad.Property(e => e.TarifaBase).HasPrecision(22, 6);
        entidad.Property(e => e.PesoBase).HasPrecision(22, 6);
        entidad.Property(e => e.ValorKiloAdicional).HasPrecision(22, 6);
        entidad.OwnsOne(e => e.Dimensiones, medidas =>
        {
            medidas.Property(d => d.Largo).HasPrecision(9, 3);
            medidas.Property(d => d.Ancho).HasPrecision(9, 3);
            medidas.Property(d => d.Alto).HasPrecision(9, 3);
        });

        entidad.OwnsOne(e => e.Remitente, ConfigurarParticipante);
        entidad.OwnsOne(e => e.Destinatario, ConfigurarParticipante);
        entidad.OwnsOne(e => e.Liquidacion, importes =>
        {
            importes.ToTable("Liquidaciones");
            importes.Property(l => l.Volumen).HasPrecision(26, 9);
            importes.Property(l => l.PorcentajeIva).HasPrecision(9, 6);
            importes.Property(l => l.PorcentajeRecargo).HasPrecision(9, 6);
            importes.Property(l => l.ValorBruto).HasPrecision(24, 2);
            importes.Property(l => l.Recargo).HasPrecision(24, 2);
            importes.Property(l => l.Subtotal).HasPrecision(24, 2);
            importes.Property(l => l.Iva).HasPrecision(24, 2);
            importes.Property(l => l.Total).HasPrecision(24, 2);
        });
    }

    /// <summary>Define las columnas del remitente o del destinatario y su relación con la ciudad.</summary>
    private static void ConfigurarParticipante(OwnedNavigationBuilder<Envio, Participante> persona)
    {
        persona.HasOne<Ciudad>().WithMany().HasForeignKey(p => p.IdCiudad).OnDelete(DeleteBehavior.Restrict);
        persona.Property(p => p.Ciudad).HasMaxLength(100);
        persona.Property(p => p.PrimerNombre).HasMaxLength(80);
        persona.Property(p => p.SegundoNombre).HasMaxLength(80);
        persona.Property(p => p.PrimerApellido).HasMaxLength(80);
        persona.Property(p => p.SegundoApellido).HasMaxLength(80);
        persona.Property(p => p.Direccion).HasMaxLength(200);
        persona.Property(p => p.Telefono).HasMaxLength(20);
        persona.OwnsOne(p => p.Documento, documento =>
        {
            documento.Property(d => d.Tipo).HasConversion<string>().HasMaxLength(12);
            documento.Property(d => d.Numero).HasMaxLength(30);
        });
    }
}
