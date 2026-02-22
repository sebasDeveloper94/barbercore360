using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Interfaces
{
    public interface ICitaRepository
    {
        Task<bool> ExisteConflictoHorario(
            Guid usuarioId,
            DateTime inicio,
            DateTime fin);
    }
}
