using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Entities
{
    public class Servicio
    {
        public Guid Id { get; private set; }

        public string Nombre { get; private set; }

        public decimal PrecioBase { get; private set; }

        public int DuracionMinutos { get; private set; }

        public bool Activo { get; private set; }

        private Servicio() { }

        public Servicio(string nombre, decimal precioBase, int duracionMinutos)
        {
            if (precioBase <= 0)
                throw new ArgumentException("El precio debe ser mayor a cero");

            if (duracionMinutos <= 0)
                throw new ArgumentException("La duración debe ser mayor a cero");

            Id = Guid.NewGuid();
            Nombre = nombre;
            PrecioBase = precioBase;
            DuracionMinutos = duracionMinutos;
            Activo = true;
        }

        public void CambiarPrecio(decimal nuevoPrecio)
        {
            if (nuevoPrecio <= 0)
                throw new ArgumentException("El precio debe ser mayor a cero");

            PrecioBase = nuevoPrecio;
        }

        public void CambiarDuracion(int minutos)
        {
            if (minutos <= 0)
                throw new ArgumentException("Duración inválida");

            DuracionMinutos = minutos;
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
