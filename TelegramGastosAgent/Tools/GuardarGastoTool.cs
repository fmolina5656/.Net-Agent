using System.ComponentModel;
using TelegramGastosAgent.Models;
using TelegramGastosAgent.Services;

namespace TelegramGastosAgent.Tools;

public class GuardarGastoTool
{
    private readonly GastosRepository _repository;

    public GuardarGastoTool(GastosRepository repository)
    {
        _repository = repository;
    }

    [Description("Guarda un nuevo gasto en el sistema. Usa esta herramienta después de que el usuario confirme los datos. IMPORTANTE: Si no hay fecha específica del ticket, usa la fecha de HOY en formato YYYY-MM-DD.")]
    public async Task<string> GuardarGasto(
        [Description("Monto total del gasto")] decimal monto,
        [Description("Nombre del comercio o establecimiento")] string comercio,
        [Description("Fecha del gasto en formato YYYY-MM-DD. Si no se especifica, usa la fecha de HOY.")] string fecha,
        [Description("Categoría del gasto (Supermercado, Delivery, Transporte, Salud, Entretenimiento, Servicios, Otros)")] string categoria,
        [Description("Lista de items comprados, separados por comas")] string items,
        [Description("Referencia a la imagen del ticket (opcional)")] string? imagenRef = null)
    {
        DateTime fechaGasto;

        // Parsear la fecha y validar
        if (!DateTime.TryParse(fecha, out fechaGasto))
        {
            fechaGasto = DateTime.Today;
        }

        // Validar que la fecha no sea muy antigua (más de 1 año)
        if (fechaGasto < DateTime.Today.AddYears(-1))
        {
            return $"Error: La fecha {fechaGasto:yyyy-MM-dd} es muy antigua (más de 1 año). Verifica la fecha del gasto. Si es un gasto reciente, usa la fecha de hoy: {DateTime.Today:yyyy-MM-dd}";
        }

        // Validar que la fecha no sea futura
        if (fechaGasto > DateTime.Today)
        {
            return $"Error: La fecha {fechaGasto:yyyy-MM-dd} es futura. Los gastos deben ser de hoy o del pasado.";
        }

        var gasto = new Gasto
        {
            Monto = monto,
            Comercio = comercio,
            Fecha = fechaGasto,
            Categoria = categoria,
            Items = items.Split(',').Select(i => i.Trim()).Where(i => !string.IsNullOrEmpty(i)).ToList(),
            ImagenRef = imagenRef,
            FechaRegistro = DateTime.Now
        };

        await _repository.SaveAsync(gasto);

        return $"Gasto guardado exitosamente: {comercio} - ${monto:N2} en {categoria} el {fechaGasto:dd/MM/yyyy}";
    }
}
