using Barberia.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Services
{
    public class AgendaDomainService
    {
        private readonly ICitaRepository _citaRepository;

        public AgendaDomainService(ICitaRepository citaRepository)
        {
            _citaRepository = citaRepository;
        }

        public async Task ValidarDisponibilidadBarbero(
            Guid usuarioId,
            DateTime inicio,
            DateTime fin)
        {
            var existeConflicto =
                await _citaRepository.ExisteConflictoHorario(
                    usuarioId,
                    inicio,
                    fin);

            if (existeConflicto)
                throw new InvalidOperationException(
                    "El barbero ya tiene una cita en ese horario");
        }
    }
}
