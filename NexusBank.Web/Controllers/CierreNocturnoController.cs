using Microsoft.AspNetCore.Mvc;
using NexusBank.Application.Interfaces;

namespace NexusBank.Web.Controllers
{
    public class CierreNocturnoController : Controller
    {

        private readonly IProcesadorDePagos _procesador;
        public CierreNocturnoController(IProcesadorDePagos procesador)
        {
            _procesador = procesador;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost] // Este atributo indica que este método solo responde a envíos de formularios
        public IActionResult Ejecutar(string montosTexto, string moneda)
        {
            // 1. Transformar los datos crudos (El string separado por comas) en algo útil (List<decimal>)
            List<decimal> montosProcesar = new List<decimal>();

            // Separamos el string por comas
            string[] montosArray = montosTexto.Split(',');

            foreach (var montoStr in montosArray)
            {
                // Limpiamos espacios en blanco y convertimos a decimal
                if (decimal.TryParse(montoStr.Trim(), out decimal montoValidado))
                {
                    montosProcesar.Add(montoValidado);
                }
                else
                {
                    // Podríamos manejar errores de formato aquí, pero por ahora los ignoramos
                    Console.WriteLine($"El valor '{montoStr}' no es un número válido.");
                }
            }

            // 2. Aquí es donde ocurre la magia de la Arquitectura Hexagonal.
            // El Controlador le pasa los datos limpios al Caso de Uso (Aplicación)
            try
            {
                _procesador.ProcesarLote(montosProcesar, moneda);

                // Si todo va bien, mostramos un mensaje (TempData sobrevive a una redirección)
                TempData["MensajeExito"] = $"Se procesaron {montosProcesar.Count} transacciones en {moneda} correctamente.";
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = $"Ocurrió un error crítico: {ex.Message}";
            }

            // 3. Volvemos a mostrar la pantalla inicial
            return RedirectToAction("Index");
        }


    }
}