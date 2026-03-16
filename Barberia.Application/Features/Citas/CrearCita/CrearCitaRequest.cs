using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Application.Features.Citas.CrearCita
{
    public class CrearCitaRequest
    {
        public Guid ClienteId { get; set; }
        public Guid ServicioId { get; set; }
        public Guid UsuarioId { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public string? Observaciones { get; set; }
        public int CanalOrigen { get; set; }
    }
}
