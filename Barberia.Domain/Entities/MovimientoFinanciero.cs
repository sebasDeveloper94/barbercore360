using Barberia.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Entities
{
    public class MovimientoFinanciero
    {
        public Guid Id { get; private set; }

        public TipoMovimientoFinanciero Tipo { get; private set; }

        public decimal Monto { get; private set; }

        public DateTime Fecha { get; private set; }

        public Guid? CitaId { get; private set; }

        public string Descripcion { get; private set; }

        private MovimientoFinanciero() { }

        public MovimientoFinanciero(
            TipoMovimientoFinanciero tipo,
            decimal monto,
            DateTime fecha,
            string descripcion,
            Guid? citaId = null)
        {
            if (monto <= 0)
                throw new ArgumentException("Monto inválido");

            Id = Guid.NewGuid();
            Tipo = tipo;
            Monto = monto;
            Fecha = fecha;
            Descripcion = descripcion;
            CitaId = citaId;
        }
    }
}
