using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Interfaces
{
    public interface IServicioRepository
    {
        Task<int> ObtenerDuracionServicio(Guid servicioId);
    }
}
