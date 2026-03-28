using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Application.Features.Citas.ListarCitas
{
    public class ListarCitasResponse
    {
        public Guid Id { get; set; }
        public string Cliente { get; set; }
        public string Servicio { get; set; }
        public string Barbero { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }
    }
}
