using System.ComponentModel;
using System.Text;
using Microsoft.Extensions.AI;
using TelegramGastosAgent.Services;

namespace TelegramGastosAgent.Tools;

public class GenerarPlanAccionTool
{
    private readonly GastosRepository _repository;
    private readonly IChatClient _chatClient;

    public GenerarPlanAccionTool(GastosRepository repository, IChatClient chatClient)
    {
        _repository = repository;
        _chatClient = chatClient;
    }

    [Description("Analiza los gastos del usuario y genera un plan de acción personalizado con recomendaciones financieras para mejorar su situación económica.")]
    public async Task<string> GenerarPlanAccion(
        [Description("Período a analizar: 'mes' o 'año'")] string periodo = "mes",
        [Description("Presupuesto mensual disponible (opcional)")] decimal? presupuesto = null,
        [Description("Objetivo financiero específico, ej: 'ahorrar para vacaciones' (opcional)")] string? objetivo = null)
    {
        DateTime fechaDesde;
        DateTime fechaHasta = DateTime.Now;

        switch (periodo.ToLower())
        {
            case "mes":
                fechaDesde = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                break;
            case "año":
            case "ano":
                fechaDesde = new DateTime(DateTime.Now.Year, 1, 1);
                break;
            default:
                return "Error: Período no válido. Usa 'mes' o 'año'";
        }

        var gastos = await _repository.GetByDateRangeAsync(fechaDesde, fechaHasta);

        if (!gastos.Any())
        {
            return "No hay gastos registrados en el período seleccionado. Registra algunos gastos primero.";
        }

        var totalGeneral = gastos.Sum(g => g.Monto);
        var porCategoria = gastos
            .GroupBy(g => g.Categoria)
            .Select(g => new
            {
                Categoria = g.Key,
                Total = g.Sum(x => x.Monto),
                CantidadGastos = g.Count(),
                PromedioGasto = g.Average(x => x.Monto),
                Porcentaje = (g.Sum(x => x.Monto) / totalGeneral) * 100
            })
            .OrderByDescending(c => c.Total)
            .ToList();

        // Construir contexto para el LLM
        var contexto = new StringBuilder();
        contexto.AppendLine($"Período analizado: {fechaDesde:dd/MM/yyyy} - {fechaHasta:dd/MM/yyyy}");
        contexto.AppendLine($"Total gastado: ${totalGeneral:N2}");

        if (presupuesto.HasValue)
        {
            var diferencia = presupuesto.Value - totalGeneral;
            contexto.AppendLine($"Presupuesto: ${presupuesto.Value:N2}");
            contexto.AppendLine($"Balance: ${diferencia:N2} ({(diferencia >= 0 ? "dentro del presupuesto" : "SOBREPASADO")})");
        }

        if (!string.IsNullOrEmpty(objetivo))
        {
            contexto.AppendLine($"Objetivo: {objetivo}");
        }

        contexto.AppendLine("\nDesglose por categoría:");
        foreach (var cat in porCategoria)
        {
            contexto.AppendLine($"- {cat.Categoria}: ${cat.Total:N2} ({cat.Porcentaje:F1}%) - {cat.CantidadGastos} gastos - Promedio: ${cat.PromedioGasto:N2}");
        }

        // Top 5 gastos más grandes
        var topGastos = gastos.OrderByDescending(g => g.Monto).Take(5).ToList();
        if (topGastos.Any())
        {
            contexto.AppendLine("\nGastos más grandes:");
            foreach (var gasto in topGastos)
            {
                contexto.AppendLine($"- {gasto.Fecha:dd/MM}: {gasto.Comercio} - ${gasto.Monto:N2} ({gasto.Categoria})");
            }
        }

        // Prompt para el LLM
        var prompt = $@"Eres un asesor financiero personal experto. Analiza los siguientes datos de gastos y genera un plan de acción concreto y personalizado.

DATOS:
{contexto}

INSTRUCCIONES:
1. Identifica las áreas problemáticas (categorías con gasto excesivo)
2. Detecta oportunidades de ahorro específicas
3. Genera un plan de acción con 3-5 recomendaciones CONCRETAS y ACCIONABLES
4. Cada recomendación debe tener:
   - Acción específica a tomar
   - Ahorro estimado
   - Prioridad (Alta/Media/Baja)
5. Si hay presupuesto u objetivo, úsalo para personalizar las recomendaciones
6. Sé directo, conciso y motivador
7. Usa emojis para hacer el mensaje más visual

FORMATO DE RESPUESTA:
📊 ANÁLISIS DE TUS GASTOS

[Resumen breve de la situación]

🎯 PLAN DE ACCIÓN

1. [Acción 1] - Prioridad: [X]
   💰 Ahorro estimado: $[X]
   ➡️ [Cómo hacerlo]

2. [Acción 2]...

💡 CONSEJO PRINCIPAL
[Un consejo clave personalizado]

✅ PRÓXIMOS PASOS
[2-3 acciones inmediatas]";

        try
        {
            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.User, prompt)
            };

            var response = await _chatClient.CompleteAsync(messages);
            var plan = response.Message.Text?.Trim() ?? "No se pudo generar el plan de acción.";

            return plan;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[GenerarPlanAccion] ERROR: {ex.Message}");
            return $"Error al generar el plan de acción: {ex.Message}";
        }
    }
}
