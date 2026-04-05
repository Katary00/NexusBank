
using NexusBank.Domain.Models;
using NexusBank.Domain.Repositories;

namespace NexusBank.Application.Services
{
    public class ProcesadorDePagos
    {
        private readonly IRepositorioTransacciones _repositorioTransacciones;
        private readonly IPoliticaComisiones _politicaComisiones;

        public ProcesadorDePagos(IRepositorioTransacciones repositorioTransacciones, IPoliticaComisiones politicaComisiones)
        {
            _repositorioTransacciones = repositorioTransacciones;
            _politicaComisiones = politicaComisiones;
        }

        public void ProcesarLote(List<decimal> montos, string moneda)
        {
            foreach (var monto in montos)
            {
                try
                {
                    decimal comision = _politicaComisiones.ObtenerComision(monto);
                    var transaccion = new Transaccion(monto, moneda);
                    transaccion.AplicarComision(comision);
                    _repositorioTransacciones.Guardar(transaccion);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al procesar transacción de monto {monto}: {ex.Message}");
                    continue;
                }


            }

        }
    }
}
