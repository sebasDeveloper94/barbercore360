using Barberia.Domain.DTOs;
using Barberia.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Infrastructure.Persistence.Repositories
{
    public class CitaConsultaRepository : ICitaConsultaRepository
    {
        private readonly BarberiaDbContext _context;

        public CitaConsultaRepository(BarberiaDbContext context)
        {
            _context = context;
        }

        public async Task<List<CitaListadoDto>> ObtenerListado()
        {
            return await _context.Citas
                .Include(x => x.Cliente)
                .Include(x => x.Servicio)
                .Include(x => x.Usuario)
                .OrderBy(x => x.FechaHoraInicio)
                .Select(x => new CitaListadoDto
                {
                    Id = x.Id,
                    Cliente = x.Cliente.Nombre,
                    Servicio = x.Servicio.Nombre,
                    Barbero = x.Usuario.Nombre,
                    Inicio = x.FechaHoraInicio,
                    Fin = x.FechaHoraFin
                })
                .ToListAsync();
        }
    }
}
