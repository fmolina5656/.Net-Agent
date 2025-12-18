using System.ComponentModel;
using System.Text;
using TelegramGastosAgent.Services;

namespace TelegramGastosAgent.Tools;

public class ListarGastosTool
{
    private readonly GastosRepository _repository;

    public ListarGastosTool(GastosRepository repository)
    {
        _repository = repository;
    }

    [Description("Lista los gastos filtrados por período de tiempo y/o categoría. Si no se especifica período, muestra los últimos 30 días.")]
    public async Task<string> ListarGastos(
        [Description("Fecha de inicio en formato YYYY-MM-DD (opcional)")] string? desde = null,
        [Description("Fecha de fin en formato YYYY-MM-DD (opcional)")] string? hasta = null,
        [Description("Categoría para filtrar (opcional)")] string? categoria = null)
    {
        var fechaDesde = string.IsNullOrEmpty(desde) ? DateTime.Now.AddDays(-30) : DateTime.Parse(desde);
        var fechaHasta = string.IsNullOrEmpty(hasta) ? DateTime.Now : DateTime.Parse(hasta);

        var gastos = string.IsNullOrEmpty(categoria)
            ? await _repository.GetByDateRangeAsync(fechaDesde, fechaHasta)
            : await _repository.GetByDateRangeAndCategoriaAsync(fechaDesde, fechaHasta, categoria);

        if (!gastos.Any())
        {
            return $"No se encontraron gastos{(string.IsNullOrEmpty(categoria) ? "" : $" en {categoria}")} entre {fechaDesde:dd/MM/yyyy} y {fechaHasta:dd/MM/yyyy}";
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Gastos {(string.IsNullOrEmpty(categoria) ? "" : $"de {categoria} ")}desde {fechaDesde:dd/MM/yyyy} hasta {fechaHasta:dd/MM/yyyy}:");
        sb.AppendLine();

        var total = 0m;
        foreach (var gasto in gastos.OrderByDescending(g => g.Fecha))
        {
            sb.AppendLine($"• {gasto.Fecha:dd/MM} - {gasto.Comercio} ({gasto.Categoria}): ${gasto.Monto:N2}");
            if (gasto.Items.Any())
            {
                sb.AppendLine($"  Items: {string.Join(", ", gasto.Items)}");
            }
            total += gasto.Monto;
        }

        sb.AppendLine();
        sb.AppendLine($"Total: ${total:N2} ({gastos.Count} gastos)");

        return sb.ToString();
    }
}
