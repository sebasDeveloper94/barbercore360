using System;
using System.Collections.Generic;
using System.Text;

namespace Barberia.Domain.Entities
{
    public class Insumo
    {
        public Guid Id { get; private set; }

        public string Nombre { get; private set; }

        public decimal CostoUnitario { get; private set; }

        public int StockActual { get; private set; }

        public bool Activo { get; private set; }

        private Insumo() { }

        public Insumo(string nombre, decimal costoUnitario, int stockInicial)
        {
            if (costoUnitario < 0)
                throw new ArgumentException("Costo inválido");

            if (stockInicial < 0)
                throw new ArgumentException("Stock inválido");

            Id = Guid.NewGuid();
            Nombre = nombre;
            CostoUnitario = costoUnitario;
            StockActual = stockInicial;
            Activo = true;
        }

        public void AjustarStock(int cantidad)
        {
            if (StockActual + cantidad < 0)
                throw new InvalidOperationException("Stock insuficiente");

            StockActual += cantidad;
        }

        public void CambiarCosto(decimal nuevoCosto)
        {
            if (nuevoCosto < 0)
                throw new ArgumentException("Costo inválido");

            CostoUnitario = nuevoCosto;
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
