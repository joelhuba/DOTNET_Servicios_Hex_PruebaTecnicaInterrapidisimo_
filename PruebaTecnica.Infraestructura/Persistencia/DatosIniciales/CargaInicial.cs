using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Persistencia.Contexto;

namespace PruebaTecnica.Infraestructura.Persistencia.DatosIniciales;

/// <summary>Carga los datos mínimos para operar. Es idempotente: solo inserta lo que falta.</summary>
internal sealed class CargaInicial(LogisticaContexto contexto, IServicioContrasena contrasenas)
{
    /// <summary>
    /// Inserta el usuario operador, las ciudades, los parámetros, los rangos y el contador que no existan, sin
    /// modificar los registros actuales.
    /// </summary>
    /// <param name="contrasenaInicial">Contraseña del operador. Solo es obligatoria si el usuario no existe.</param>
    /// <param name="cancelacion">Token para cancelar la operación.</param>
    /// <exception cref="InvalidOperationException">Falta la contraseña para crear el usuario operador.</exception>
    public async Task EjecutarAsync(string? contrasenaInicial, CancellationToken cancelacion = default)
    {
        await using var transaccion = await contexto.Database.BeginTransactionAsync(cancelacion);

        if (!await contexto.Usuarios.AnyAsync(u => u.Nombre == "operador", cancelacion))
        {
            if (string.IsNullOrWhiteSpace(contrasenaInicial))
                throw new InvalidOperationException("Configure DatosIniciales:Contrasena para crear el usuario operador.");
            var (hash, sal) = contrasenas.CrearHash(contrasenaInicial);
            contexto.Usuarios.Add(new Usuario(0, "operador", hash, sal));
        }

        var ciudades = await contexto.Ciudades.Select(c => c.IdCiudad).ToListAsync(cancelacion);
        contexto.Ciudades.AddRange(Capitales.Where(c => !ciudades.Contains(c.IdCiudad)));

        var parametros = await contexto.Parametros.Select(p => p.Codigo).ToListAsync(cancelacion);
        contexto.Parametros.AddRange(Parametros.Where(p => !parametros.Contains(p.Codigo)));

        
        var rangos = await contexto.RangosValorDeclarado.Select(r => r.IdRango).ToListAsync(cancelacion);
        contexto.RangosValorDeclarado.AddRange(Rangos.Where(r => !rangos.Contains(r.IdRango)));

        if (!await contexto.Consecutivos.AnyAsync(c => c.Codigo == "Remesa", cancelacion))
        {
            var ultima = await contexto.Envios.MaxAsync(e => (long?)e.NumeroRemesa, cancelacion);
            contexto.Consecutivos.Add(new Consecutivo("Remesa", ultima ?? 1_000_000));
        }
        await contexto.SaveChangesAsync(cancelacion);
        await transaccion.CommitAsync(cancelacion);
    }

    /// <summary>Tarifas, límites e IVA iniciales.</summary>
    private static readonly ParametroNegocio[] Parametros =
    [
        new("TarifaBase", 45_000m), new("PesoBase", 5m), new("ValorKiloAdicional", 2_000m),
        new("ValorDeclaradoMaximo", 1_500_000m), new("VolumenMaximo", 1.2m), new("PorcentajeIva", 19m)
    ];

    /// <summary>Rangos iniciales de recargo según el valor declarado.</summary>
    private static readonly Tramo[] Rangos =
    [
        new(1, 100_000m, 1m), new(2, 500_000m, 1.5m), new(3, 750_000m, 2.5m),
        new(4, 1_000_000m, 3m), new(5, 1_500_000m, 4m)
    ];

    /// <summary>Ciudades capitales iniciales, identificadas con su código DANE.</summary>
    private static readonly Ciudad[] Capitales =
    [
        new(5001, "Medellín"), new(8001, "Barranquilla"), new(11001, "Bogotá D.C."),
        new(13001, "Cartagena de Indias"), new(15001, "Tunja"), new(17001, "Manizales"),
        new(18001, "Florencia"), new(19001, "Popayán"), new(20001, "Valledupar"),
        new(23001, "Montería"), new(27001, "Quibdó"), new(41001, "Neiva"),
        new(44001, "Riohacha"), new(47001, "Santa Marta"), new(50001, "Villavicencio"),
        new(52001, "Pasto"), new(54001, "Cúcuta"), new(63001, "Armenia"),
        new(66001, "Pereira"), new(68001, "Bucaramanga"), new(70001, "Sincelejo"),
        new(73001, "Ibagué"), new(76001, "Cali"), new(81001, "Arauca"),
        new(85001, "Yopal"), new(86001, "Mocoa"), new(88001, "San Andrés"),
        new(91001, "Leticia"), new(94001, "Inírida"), new(95001, "San José del Guaviare"),
        new(97001, "Mitú"), new(99001, "Puerto Carreño")
    ];
}
