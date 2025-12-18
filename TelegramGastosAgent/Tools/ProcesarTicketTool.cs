using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.AI;
using TelegramGastosAgent.Models;

namespace TelegramGastosAgent.Tools;

public class ProcesarTicketTool
{
    private readonly IChatClient _visionClient;

    public ProcesarTicketTool(IChatClient visionClient)
    {
        _visionClient = visionClient;
    }

    [Description("Procesa una imagen de ticket o factura y extrae los datos estructurados: monto, comercio, fecha, items y categoría inferida.")]
    public async Task<string> ProcesarTicket(
        [Description("Ruta local del archivo de imagen del ticket")] string rutaImagen)
    {
        if (!File.Exists(rutaImagen))
        {
            return $"Error: No se encontró la imagen en {rutaImagen}";
        }

        var imageBytes = await File.ReadAllBytesAsync(rutaImagen);
        var base64Image = Convert.ToBase64String(imageBytes);
        var extension = Path.GetExtension(rutaImagen).ToLower();
        var mimeType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        var prompt = @$"Analiza esta imagen de un ticket o factura y extrae la siguiente información en formato JSON:

{{
  ""monto"": (número decimal con el total),
  ""comercio"": ""nombre del comercio o establecimiento"",
  ""fecha"": ""YYYY-MM-DD"",
  ""items"": [""item1"", ""item2"", ""item3""],
  ""categoriaInferida"": ""una de estas: Supermercado, Delivery, Transporte, Salud, Entretenimiento, Servicios, Otros""
}}

Instrucciones:
- Infiere la categoría basándote en el tipo de comercio y los items comprados
- Si la fecha no está clara, usa la fecha de hoy: {DateTime.Now:yyyy-MM-dd}
- Extrae hasta 5 items principales si hay muchos
- El monto debe ser el total final
- Responde SOLO con el JSON, sin texto adicional";

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.User, new List<AIContent>
            {
                new TextContent(prompt),
                new ImageContent($"data:{mimeType};base64,{base64Image}")
            })
        };

        try
        {
            var response = await _visionClient.CompleteAsync(messages);
            var jsonResponse = response.Message.Text?.Trim() ?? "";

            // Debug: mostrar respuesta del LLM
            Console.WriteLine($"[ProcesarTicket] Respuesta del LLM: {jsonResponse}");

            // Limpiar markdown code blocks si los hay
            if (jsonResponse.StartsWith("```json"))
            {
                jsonResponse = jsonResponse.Replace("```json", "").Replace("```", "").Trim();
            }
            else if (jsonResponse.StartsWith("```"))
            {
                jsonResponse = jsonResponse.Replace("```", "").Trim();
            }

            Console.WriteLine($"[ProcesarTicket] JSON limpio: {jsonResponse}");

            var ticketData = JsonSerializer.Deserialize<TicketData>(jsonResponse);

            Console.WriteLine($"[ProcesarTicket] TicketData deserializado - Monto: {ticketData?.Monto}, Comercio: {ticketData?.Comercio}");

            if (ticketData == null)
            {
                return "Error: No se pudo extraer la información del ticket";
            }

            // Retornar en formato legible para el agente
            return JsonSerializer.Serialize(new
            {
                exito = true,
                monto = ticketData.Monto,
                comercio = ticketData.Comercio,
                fecha = ticketData.Fecha.ToString("yyyy-MM-dd"),
                items = string.Join(", ", ticketData.Items),
                categoria = ticketData.CategoriaInferida,
                mensaje = $"Ticket procesado: {ticketData.Comercio} del {ticketData.Fecha:dd/MM/yyyy} por ${ticketData.Monto:N2}. Categoría: {ticketData.CategoriaInferida}. Items: {string.Join(", ", ticketData.Items)}"
            }, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ProcesarTicket] ERROR: {ex.Message}");
            Console.WriteLine($"[ProcesarTicket] StackTrace: {ex.StackTrace}");
            return $"Error al procesar el ticket: {ex.Message}";
        }
    }
}
