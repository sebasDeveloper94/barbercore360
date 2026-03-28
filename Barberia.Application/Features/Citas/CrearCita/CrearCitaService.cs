using Barberia.Domain.Entities;
using Barberia.Domain.Enums;
using Barberia.Domain.Interfaces;
using Barberia.Domain.Services;

namespace Barberia.Application.Features.Citas.CrearCita;

public class CrearCitaService
{
    private readonly AgendaDomainService _agendaService;
    private readonly IServicioRepository _servicioRepository;
    private readonly ICitaRepository _citaRepository;

    public CrearCitaService(
        AgendaDomainService agendaService,
        IServicioRepository servicioRepository,
        ICitaRepository citaRepository)
    {
        _agendaService = agendaService;
        _servicioRepository = servicioRepository;
        _citaRepository = citaRepository;
    }

    public async Task<CrearCitaResponse> Ejecutar(CrearCitaRequest request)
    {
        var duracionServicio =
            await _servicioRepository.ObtenerDuracionServicio(request.ServicioId);

        var fechaFin =
            request.FechaHoraInicio.AddMinutes(duracionServicio);

        var disponible =
            await _agendaService.ValidarDisponibilidadBarbero(
                request.UsuarioId,
                request.FechaHoraInicio,
                fechaFin);

        if (!disponible)
        {
            return new CrearCitaResponse
            {
                Exito = false,
                Mensaje = "El barbero no está disponible"
            };
        }

        var cita = new Cita(
            request.ClienteId,
            request.ServicioId,
            request.UsuarioId,
            request.FechaHoraInicio,
            fechaFin,
            (CanalOrigenCita)request.CanalOrigen,
            request.Observaciones);

        await _citaRepository.Agregar(cita);

        return new CrearCitaResponse
        {
            Exito = true,
            CitaId = cita.Id
        };
    }


}