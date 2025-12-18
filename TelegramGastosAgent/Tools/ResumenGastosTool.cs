using System.ComponentModel;
using System.Text;
using TelegramGastosAgent.Models;
using TelegramGastosAgent.Services;

namespace TelegramGastosAgent.Tools;

public class ResumenGastosTool
{
    private readonly GastosRepository _repository;

    public ResumenGastosTool(GastosRepository repository)
    {
        _repository = repository;
    }

    [Description("Genera un resumen de gastos por categoría para un período específico (día, semana, mes, año). Muestra totales y porcentajes por categoría.")]
    public async Task<string> ResumenGastos(
        [Description("Período para el resumen: 'hoy', 'semana', 'mes', 'año', o 'personalizado'")] string periodo,
        [Description("Fecha de inicio si el período es 'personalizado' (formato YYYY-MM-DD)")] string? desde = null,
        [Description("Fecha de fin si el período es 'personalizado' (formato YYYY-MM-DD)")] string? hasta = null)
    {
        DateTime fechaDesde;
        DateTime fechaHasta = DateTime.Now;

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
            case "personalizado":
                if (string.IsNullOrEmpty(desde) || string.IsNullOrEmpty(hasta))
                {
                    return "Error: Para período personalizado debes especificar 'desde' y 'hasta'";
                }
                fechaDesde = DateTime.Parse(desde);
                fechaHasta = DateTime.Parse(hasta);
                break;
            default:
                return "Error: Período no válido. Usa: 'hoy', 'semana', 'mes', 'año' o 'personalizado'";
        }

        var gastos = await _repository.GetByDateRangeAsync(fechaDesde, fechaHasta);

        if (!gastos.Any())
        {
            return $"No hay gastos registrados en el período seleccionado ({fechaDesde:dd/MM/yyyy} - {fechaHasta:dd/MM/yyyy})";
        }

        var totalGeneral = gastos.Sum(g => g.Monto);
        var porCategoria = gastos
            .GroupBy(g => g.Categoria)
            .Select(g => new ResumenCategoria
            {
                Categoria = g.Key,
                Total = g.Sum(x => x.Monto),
                CantidadGastos = g.Count(),
                Porcentaje = (g.Sum(x => x.Monto) / totalGeneral) * 100
            })
            .OrderByDescending(c => c.Total)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"Resumen de gastos - {periodo} ({fechaDesde:dd/MM/yyyy} - {fechaHasta:dd/MM/yyyy})");
        sb.AppendLine($"Total general: ${totalGeneral:N2}");
        sb.AppendLine();

        foreach (var cat in porCategoria)
        {
            sb.AppendLine($"{cat.Categoria}: ${cat.Total:N2} ({cat.Porcentaje:F1}%) - {cat.CantidadGastos} gastos");
        }

        return sb.ToString();
    }
}
