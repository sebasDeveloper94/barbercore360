using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.DTOs
{
    public class CitaListadoDto
    {
        public Guid Id { get; set; }
        public string Cliente { get; set; }
        public string Servicio { get; set; }
        public string Barbero { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }
    }
}
