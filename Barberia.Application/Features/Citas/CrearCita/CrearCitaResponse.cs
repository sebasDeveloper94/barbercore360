using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Application.Features.Citas.CrearCita
{
    public class CrearCitaResponse
    {
        public Guid CitaId { get; set; }
        public bool Exito { get; set; }
        public string? Mensaje { get; set; }
    }
}
