using Barberia.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Barberia.Infrastructure.Persistence.Repositories
{
    public class ServicioRepository : IServicioRepository
    {
        private readonly BarberiaDbContext _context;

        public ServicioRepository(BarberiaDbContext context)
        {
            _context = context;
        }

        public async Task<int> ObtenerDuracionServicio(Guid servicioId)
        {
            return await _context.Servicios
                .Where(s => s.Id == servicioId)
                .Select(s => s.DuracionMinutos)
                .FirstAsync();
        }
    }
}
