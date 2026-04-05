using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusBank.Domain.Models
{
    public class Transaccion
    {
        
        public Guid Id { get; private set; }
        public decimal Monto { get; private set; }
        public string Moneda { get; private set; }


        public Transaccion(decimal montoInicial, string monedaInicial)
        {
            this.Id = Guid.NewGuid();
            this.Monto = montoInicial;
            this.Moneda = monedaInicial;
            
        }

        public bool EsValida()
        {
            if (Monto <= 0)
            {
                return false; 
            }
            return true;
        }

        public void AplicarComision(decimal montoComision)
        {
            if (montoComision < 0)
            {
                throw new ArgumentException("La comisión no puede ser negativa.");
            }

            if (montoComision > Monto) {
                throw new InvalidOperationException("La comisión no puede ser mayor al monto de la transacción");
            }
           this.Monto -= montoComision;
        }
    }
}
