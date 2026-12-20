using FluentValidation;
using PruebaTecnica.Aplicacion.Envoltorios;
using FluentValidation.Results;
using MediatR;
using PruebaTecnica.Aplicacion.CasoDeUso.Liquidaciones;
using PruebaTecnica.Aplicacion.DTOs.Envios;
using PruebaTecnica.Aplicacion.Excepciones;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Dominio.Enumeraciones;
using PruebaTecnica.Dominio.ObjetosDeValor;
using PruebaTecnica.Dominio.Servicios;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Envios;

/// <summary>Solicita el registro de una venta a nombre del usuario autenticado.</summary>
public sealed record RegistrarEnvioComando(RegistrarEnvioSolicitud Solicitud, int IdUsuario) : IRequest<Envio>;

/// <summary>Solicita un envío por su número de remesa.</summary>
public sealed record ObtenerEnvioConsulta(long NumeroRemesa) : IRequest<Envio>;

/// <summary>Valida los datos de la venta antes de ejecutar el caso de uso.</summary>
public sealed class RegistrarEnvioComandoValidador(IValidator<RegistrarEnvioSolicitud> validador)
    : ValidadorSolicitud<RegistrarEnvioComando, RegistrarEnvioSolicitud>(x => x.Solicitud, validador);

/// <summary>Caso de uso que registra una venta completa dentro de una transacción.</summary>
public sealed class RegistrarEnvioManejador(IUnidadDeTrabajo unidad, IEnvioRepositorio envios,
    IParametroRepositorio parametros, ICiudadRepositorio ciudades, IConsecutivoRepositorio consecutivos,
    ServicioLiquidacion servicio, TimeProvider reloj) : IRequestHandler<RegistrarEnvioComando, Envio>
{
    /// <summary>
    /// Liquida el paquete con las tarifas vigentes, comprueba el total cotizado, asigna la remesa y guarda el
    /// envío. Si un paso falla, se revierte todo, incluido el consecutivo.
    /// </summary>
    /// <exception cref="TarifaModificadaExcepcion">El total cambió desde la última cotización.</exception>
    /// <exception cref="ValidationException">Una de las ciudades no existe en el catálogo.</exception>
    public Task<Envio> Handle(RegistrarEnvioComando comando, CancellationToken cancelacion) =>
        unidad.EjecutarAsync(async ct =>
        {
            var solicitud = comando.Solicitud;
            var paquete = solicitud.Paquete.ADominio();
            var tarifas = await parametros.ObtenerAsync(ct);
            var liquidacion = servicio.Calcular(paquete, tarifas);

            // El total enviado solo sirve para detectar que la tarifa cambió antes de confirmar.
            if (solicitud.TotalEsperado is decimal total && total != liquidacion.Total)
                throw new TarifaModificadaExcepcion(liquidacion.Total);

            var origen = await CrearParticipanteAsync(solicitud.Remitente, TipoParticipante.Remitente, ct);
            var destino = await CrearParticipanteAsync(solicitud.Destinatario, TipoParticipante.Destinatario, ct);

            var envio = new Envio
            {
                NumeroRemesa = await consecutivos.SiguienteRemesaAsync(ct),
                FechaRegistro = reloj.GetUtcNow(),
                IdUsuario = comando.IdUsuario,
                Remitente = origen,
                Destinatario = destino,
                Dimensiones = paquete.Dimensiones,
                Peso = paquete.Peso,
                ValorDeclarado = paquete.ValorDeclarado,
                TarifaBase = tarifas.TarifaBase,
                PesoBase = tarifas.PesoBase,
                ValorKiloAdicional = tarifas.ValorKiloAdicional,
                Liquidacion = liquidacion
            };
            envios.Agregar(envio);
            return envio;
        }, cancelacion);

    /// <summary>Comprueba la ciudad y construye el participante con el nombre vigente en el catálogo.</summary>
    private async Task<Participante> CrearParticipanteAsync(ParticipanteSolicitud datos,
        TipoParticipante tipo, CancellationToken cancelacion)
    {
        var ciudad = await ciudades.ObtenerAsync(datos.IdCiudad, cancelacion)
            ?? throw new ValidationException(new[]
            {
                new ValidationFailure($"{tipo}.IdCiudad", Constantes.Mensajes.CiudadInexistente)
            });

        return new Participante
        {
            Documento = new Documento(datos.TipoDocumento, datos.NumeroDocumento),
            PrimerNombre = datos.PrimerNombre, SegundoNombre = datos.SegundoNombre,
            PrimerApellido = datos.PrimerApellido, SegundoApellido = datos.SegundoApellido,
            IdCiudad = ciudad.IdCiudad, Ciudad = ciudad.Nombre,
            Direccion = datos.Direccion, Telefono = datos.Telefono
        };
    }
}

/// <summary>Caso de uso para consultar un envío registrado.</summary>
public sealed class ObtenerEnvioManejador(IEnvioRepositorio envios) : IRequestHandler<ObtenerEnvioConsulta, Envio>
{
    /// <summary>Devuelve el envío con sus datos originales.</summary>
    /// <exception cref="RemesaNoEncontradaExcepcion">No existe un envío con ese número.</exception>
    public async Task<Envio> Handle(ObtenerEnvioConsulta consulta, CancellationToken cancelacion)
        => await envios.ObtenerAsync(consulta.NumeroRemesa, cancelacion)
            ?? throw new RemesaNoEncontradaExcepcion(consulta.NumeroRemesa);
}
