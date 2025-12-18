using System.ComponentModel;
using System.Text;
using TelegramGastosAgent.Services;

namespace TelegramGastosAgent.Tools;

public class BuscarGastoTool
{
    private readonly GastosRepository _repository;

    public BuscarGastoTool(GastosRepository repository)
    {
        _repository = repository;
    }

    [Description("Busca gastos por texto libre. Busca en el nombre del comercio, items comprados y categoría.")]
    public async Task<string> BuscarGasto(
        [Description("Texto a buscar en comercio, items o categoría")] string query)
    {
        var gastos = await _repository.SearchAsync(query);

        if (!gastos.Any())
        {
            return $"No se encontraron gastos que contengan '{query}'";
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Resultados para '{query}' ({gastos.Count} encontrados):");
        sb.AppendLine();

        var total = 0m;
        foreach (var gasto in gastos.OrderByDescending(g => g.Fecha))
        {
            sb.AppendLine($"• {gasto.Fecha:dd/MM/yyyy} - {gasto.Comercio} ({gasto.Categoria}): ${gasto.Monto:N2}");
            if (gasto.Items.Any())
            {
                sb.AppendLine($"  Items: {string.Join(", ", gasto.Items)}");
            }
            total += gasto.Monto;
        }

        sb.AppendLine();
        sb.AppendLine($"Total: ${total:N2}");

        return sb.ToString();
    }
}
