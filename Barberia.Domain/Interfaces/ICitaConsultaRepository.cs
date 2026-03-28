using Barberia.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Interfaces
{
    public interface ICitaConsultaRepository
    {
        Task<List<CitaListadoDto>> ObtenerListado();
    }
}
