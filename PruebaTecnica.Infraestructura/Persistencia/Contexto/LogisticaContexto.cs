using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Persistencia.Configuraciones;

namespace PruebaTecnica.Infraestructura.Persistencia.Contexto;

/// <summary>Contexto de EF Core que representa la base de datos de logística.</summary>
public sealed class LogisticaContexto(DbContextOptions<LogisticaContexto> opciones) : DbContext(opciones)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<Envio> Envios => Set<Envio>();
    internal DbSet<ParametroNegocio> Parametros => Set<ParametroNegocio>();
    internal DbSet<Tramo> RangosValorDeclarado => Set<Tramo>();
    internal DbSet<Consecutivo> Consecutivos => Set<Consecutivo>();

    /// <summary>
    /// Define las tablas, claves, índices y longitudes a partir de las cuales se generan las migraciones.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.HasCharSet("utf8mb4");
        modelo.ApplyConfiguration(new EnvioConfiguracion());
        modelo.Entity<Usuario>(usuario =>
        {
            usuario.HasKey(u => u.IdUsuario);
            usuario.HasIndex(u => u.Nombre).IsUnique();
            usuario.Property(u => u.Nombre).HasMaxLength(100);
            usuario.Property(u => u.Hash).HasMaxLength(32);
            usuario.Property(u => u.Sal).HasMaxLength(16);
        });
        modelo.Entity<Ciudad>(ciudad =>
        {
            ciudad.HasKey(c => c.IdCiudad);
            ciudad.Property(c => c.IdCiudad).ValueGeneratedNever();
            ciudad.Property(c => c.Nombre).HasMaxLength(100);
        });
        modelo.Entity<ParametroNegocio>(parametro =>
        {
            parametro.ToTable("Parametros");
            parametro.HasKey(p => p.Codigo);
            parametro.Property(p => p.Codigo).HasMaxLength(50);
            parametro.Property(p => p.Valor).HasPrecision(22, 6);
        });
        modelo.Entity<Tramo>(tramo =>
        {
            tramo.ToTable("RangosValorDeclarado");
            tramo.HasKey(t => t.IdRango);
            tramo.Property(t => t.IdRango).ValueGeneratedNever();
            tramo.Property(t => t.Hasta).HasPrecision(18, 2);
            tramo.HasIndex(t => t.Hasta).IsUnique();
            tramo.Property(t => t.Porcentaje).HasPrecision(9, 6);
        });
        modelo.Entity<Consecutivo>(contador =>
        {
            contador.ToTable("Consecutivos");
            contador.HasKey(c => c.Codigo);
            contador.Property(c => c.Codigo).HasMaxLength(50);
        });
    }
}

/// <summary>Parámetro tarifario guardado como código y valor.</summary>
internal sealed record ParametroNegocio(string Codigo, decimal Valor);

/// <summary>Rango de valor declarado y su porcentaje de recargo.</summary>
internal sealed record Tramo(int IdRango, decimal Hasta, decimal Porcentaje);

/// <summary>Contador que conserva el último número asignado.</summary>
internal sealed record Consecutivo(string Codigo, long UltimoNumero);
