using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusBank.Application.Interfaces
{
    public interface IProcesadorDePagos
    {
        void ProcesarLote(List<decimal> montos, string moneda);
    }
}