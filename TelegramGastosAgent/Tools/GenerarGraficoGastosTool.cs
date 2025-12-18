using System.ComponentModel;
using System.Text;
using System.Web;
using TelegramGastosAgent.Services;

namespace TelegramGastosAgent.Tools;

public class GenerarGraficoGastosTool
{
    private readonly GastosRepository _repository;

    public GenerarGraficoGastosTool(GastosRepository repository)
    {
        _repository = repository;
    }

    [Description("Genera un gráfico visual de los gastos por categoría. Puede filtrar por período y/o categoría específica.")]
    public async Task<string> GenerarGrafico(
        [Description("Período: 'hoy', 'semana', 'mes', 'año', 'todo' (todos los gastos históricos), o 'personalizado'")] string periodo = "mes",
        [Description("Fecha de inicio si el período es 'personalizado' (formato YYYY-MM-DD)")] string? desde = null,
        [Description("Fecha de fin si el período es 'personalizado' (formato YYYY-MM-DD)")] string? hasta = null,
        [Description("Filtrar por una categoría específica (Supermercado, Delivery, Transporte, Salud, Entretenimiento, Servicios, Otros). Dejar vacío para todas las categorías.")] string? categoria = null)
    {
        DateTime fechaDesde;
        DateTime fechaHasta = DateTime.Now;
        bool mostrarTodo = false;

        switch (periodo.ToLower())
        {
            case "hoy":
                fechaDesde = DateTime.Today;
                break;
            case "semana":
                fechaDesde = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                break;
            case "mes":
                fechaDesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                break;
            case "año":
            case "ano":
                fechaDesde = new DateTime(DateTime.Now.Year, 1, 1);
                break;
            case "todo":
            case "todos":
            case "historico":
                fechaDesde = DateTime.MinValue;
                fechaHasta = DateTime.MaxValue;
                mostrarTodo = true;
                break;
            case "personalizado":
                if (string.IsNullOrEmpty(desde) || string.IsNullOrEmpty(hasta))
                {
                    return "Error: Para período personalizado debes especificar 'desde' y 'hasta'";
                }
                fechaDesde = DateTime.Parse(desde);
                fechaHasta = DateTime.Parse(hasta);
                break;
            default:
                return "Error: Período no válido. Usa: 'hoy', 'semana', 'mes', 'año', 'todo' o 'personalizado'";
        }

        // Obtener gastos con filtro opcional de categoría
        var gastos = string.IsNullOrEmpty(categoria)
            ? await _repository.GetByDateRangeAsync(fechaDesde, fechaHasta)
            : await _repository.GetByDateRangeAndCategoriaAsync(fechaDesde, fechaHasta, categoria);

        if (!gastos.Any())
        {
            var periodoMensaje = mostrarTodo ? "histórico" : $"{fechaDesde:dd/MM/yyyy} - {fechaHasta:dd/MM/yyyy}";
            var categoriaTexto = string.IsNullOrEmpty(categoria) ? "" : $" de {categoria}";
            return $"No hay gastos{categoriaTexto} en el período {periodoMensaje}";
        }

        var totalGeneral = gastos.Sum(g => g.Monto);
        var porCategoria = gastos
            .GroupBy(g => g.Categoria)
            .Select(g => new
            {
                Categoria = g.Key,
                Total = g.Sum(x => x.Monto),
                Porcentaje = (g.Sum(x => x.Monto) / totalGeneral) * 100
            })
            .OrderByDescending(c => c.Total)
            .ToList();

        // Crear gráfico de torta con QuickChart.io (versión ultra simplificada)
        var labels = string.Join(",", porCategoria.Select(c => $"\"{c.Categoria}\""));
        var data = string.Join(",", porCategoria.Select(c => c.Total));
        var backgroundColors = new[] { "#FF6384", "#36A2EB", "#FFCE56", "#4BC0C0", "#9966FF", "#FF9F40", "#FF6384" };
        var colors = string.Join(",", backgroundColors.Take(porCategoria.Count).Select(c => $"\"{c}\""));

        // Título del gráfico
        var tituloGrafico = string.IsNullOrEmpty(categoria)
            ? $"Gastos - {periodo.ToUpper()}"
            : $"{categoria} - {periodo.ToUpper()}";

        // JSON simple sin plugins complejos
        var chartConfig = $@"{{
  ""type"": ""pie"",
  ""data"": {{
    ""labels"": [{labels}],
    ""datasets"": [{{
      ""data"": [{data}],
      ""backgroundColor"": [{colors}]
    }}]
  }},
  ""options"": {{
    ""title"": {{
      ""display"": true,
      ""text"": ""{tituloGrafico}"",
      ""fontSize"": 16
    }},
    ""legend"": {{
      ""display"": true,
      ""position"": ""right""
    }},
    ""plugins"": {{
      ""datalabels"": {{
        ""display"": true,
        ""color"": ""white"",
        ""font"": {{
          ""weight"": ""bold"",
          ""size"": 14
        }}
      }}
    }}
  }}
}}";

        var encodedConfig = HttpUtility.UrlEncode(chartConfig);
        var chartUrl = $"https://quickchart.io/chart?c={encodedConfig}&width=500&height=400";

        var resumen = new StringBuilder();

        // Título del resumen
        var periodoTexto = mostrarTodo
            ? "TODO EL HISTORIAL"
            : $"{periodo.ToUpper()} ({fechaDesde:dd/MM/yyyy} - {fechaHasta:dd/MM/yyyy})";

        var categoriaFiltro = string.IsNullOrEmpty(categoria) ? "" : $" - {categoria}";

        resumen.AppendLine($"📊 Gráfico de gastos{categoriaFiltro} - {periodoTexto}");
        resumen.AppendLine($"💰 Total: ${totalGeneral:N2}");
        resumen.AppendLine();

        foreach (var cat in porCategoria)
        {
            resumen.AppendLine($"• {cat.Categoria}: ${cat.Total:N2} ({cat.Porcentaje:F1}%)");
        }

        resumen.AppendLine();
        resumen.AppendLine("--- GRAFICO_URL_START ---");
        resumen.AppendLine(chartUrl);
        resumen.AppendLine("--- GRAFICO_URL_END ---");

        return resumen.ToString();
    }
}
