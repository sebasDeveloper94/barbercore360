using Barberia.Domain.Entities;
using Barberia.Domain.Interfaces;
using Barberia.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Barberia.Infrastructure.Persistence.Repositories
{
    public class CitaRepository : ICitaRepository
    {
        private readonly BarberiaDbContext _context;

        public CitaRepository(BarberiaDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExisteConflictoHorario(
            Guid usuarioId,
            DateTime inicio,
            DateTime fin)
        {
            return await _context.Citas
                .AnyAsync(c =>
                    c.UsuarioId == usuarioId &&
                    c.Estado != Domain.Enums.EstadoCita.Cancelada &&
                    (
                        inicio < c.FechaHoraFin &&
                        fin > c.FechaHoraInicio
                    ));
        }


        public async Task Agregar(Cita cita)
        {
            _context.Citas.Add(cita);
            await _context.SaveChangesAsync();
        }




    }
}
