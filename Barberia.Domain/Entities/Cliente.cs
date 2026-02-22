using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Entities
{
    public class Cliente
    {
        public Guid Id { get; private set; }

        public string Nombre { get; private set; }

        public string Telefono { get; private set; }

        public string? Email { get; private set; }

        public DateTime FechaRegistro { get; private set; }

        public string? Observaciones { get; private set; }

        private Cliente() { }

        public Cliente(string nombre, string telefono, string? email)
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
            Telefono = telefono;
            Email = email;
            FechaRegistro = DateTime.UtcNow;
        }

        public void ActualizarContacto(string telefono, string? email)
        {
            Telefono = telefono;
            Email = email;
        }

        public void AgregarObservacion(string observacion)
        {
            Observaciones = observacion;
        }
    }
}
