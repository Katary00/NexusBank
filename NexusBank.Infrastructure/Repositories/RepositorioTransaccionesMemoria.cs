using NexusBank.Domain.Models;
using NexusBank.Domain.Repositories;


namespace NexusBank.Infrastructure.Repositories
{
    public class RepositorioTransaccionesMemoria : IRepositorioTransacciones
    {

        private static List<Transaccion> _transacciones = new List<Transaccion>();
        public void Guardar(Transaccion transaccion)
        {
            _transacciones.Add(transaccion);
            Console.WriteLine($"[BASE DE DATOS] Transacción guardada. ID: {transaccion.Id} - Monto Final: {transaccion.Monto}");
        }
    }
}

