using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CalculadoraWeb.Models;
using System.Globalization;
using System.Text.Json;
using System.Text;

namespace CalculadoraWeb.Controllers
{
public class HomeController : Controller
{
    
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private const string HistorialOperaciones = "HistorialOperacionesCalculadora";

    [HttpGet]
    public IActionResult Index()
    {
        var vmEstado = new EstadoCalculadoraVM
        {
            historialOperaciones = ObtenerHistorial()
        };
        return View(vmEstado);
    }

    [HttpPost]
    public IActionResult Calculo(EstadoCalculadoraVM model)
    {
        var Historial = ObtenerHistorial();

        if (!model.Numero1.HasValue || !model.Numero2.HasValue)
    {
        model.Error = "Por favor ingrese los dos valores";
        model.ResultadoTexto = null;
        model.historialOperaciones = Historial;
        return View("Index", model);
    }

        double n1 = model.Numero1.Value;
        double n2 = model.Numero2.Value;

        var calcular = new Operaciones
        {
            Numero1 = n1,
            Numero2 = n2
        };

        try
        {
            (double resultado, string simbolo) = model.Operacion switch
            {
                "Suma" => (calcular.Sumar(), "+"),
                "Resta" => (calcular.Restar(), "-"),
                "Multiplicación" => (calcular.Multiplicar(), "x"),
                "División" => (calcular.Dividir(), "/"),
                _=> throw new ArgumentException("Seleccionar una operación válida.")
            };

            string resultadoFinal = resultado.ToString("0.##", CultureInfo.InvariantCulture);
            string Numero1Formato = model.Numero1.Value.ToString("0.##", CultureInfo.InvariantCulture);
            string Numero2Formato = model.Numero2.Value.ToString("0.##", CultureInfo.InvariantCulture);

            model.ResultadoTexto = resultadoFinal;
            model.Error = null;

            string hora = DateTime.Now.ToString("HH:mm:ss");
            string registroHistorial = $"{hora} -> {Numero1Formato} {simbolo} {Numero2Formato} = {resultadoFinal}";

            Historial.Insert(0, registroHistorial);
            GuardarHistorial(Historial);

            model.LimpiarCampos();
        }
        catch (Exception ex)
        {
            model.Error = ex.Message;
            model.ResultadoTexto = null;
        }

        ModelState.Clear();
        model.historialOperaciones = Historial;
        return View("Index", model);
    }

    [HttpPost]
    public IActionResult Limpiar()
        {
            HttpContext.Session.Remove(HistorialOperaciones);
            return RedirectToAction(nameof(Index));
        }

    [HttpGet]
    public IActionResult GenerarCsv()
        {
            var Historial = ObtenerHistorial();
            var sb = new StringBuilder();
            sb.AppendLine("Registro");

            foreach (var item in Historial)
            {
                string seguro = item.Replace("\"", "\"\"");
                sb.AppendLine($"\"{seguro}\"");
            }

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"historial_calculadora_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }
    
     private List<string> ObtenerHistorial()
        {
            string? json = HttpContext.Session.GetString(HistorialOperaciones);
            if (string.IsNullOrEmpty(json))
                return new List<string>();

            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }

        private void GuardarHistorial(List<string> historial)
        {
            string json = JsonSerializer.Serialize(historial);
            HttpContext.Session.SetString(HistorialOperaciones, json);
        }
}
}