using Barberia.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; private set; }

        public string Nombre { get; private set; }

        public string Email { get; private set; }

        public RolUsuario Rol { get; private set; }

        public DateTime FechaCreacion { get; private set; }

        public bool Activo { get; private set; }

        private Usuario() { }

        public Usuario(string nombre, string email, RolUsuario rol)
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
            Email = email;
            Rol = rol;
            FechaCreacion = DateTime.UtcNow;
            Activo = true;
        }

        public void Desactivar()
        {
            Activo = false;
        }

        public void Activar()
        {
            Activo = true;
        }
    }
}
