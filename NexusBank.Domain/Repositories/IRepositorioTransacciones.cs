using NexusBank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusBank.Domain.Repositories
{
    public interface IRepositorioTransacciones
    {
        void Guardar(Transaccion transaccion);
    }
}