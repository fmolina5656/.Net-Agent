using System.Text.Json.Serialization;

namespace TelegramGastosAgent.Models;

public class TicketData
{
    [JsonPropertyName("monto")]
    public decimal Monto { get; set; }

    [JsonPropertyName("comercio")]
    public string Comercio { get; set; } = string.Empty;

    [JsonPropertyName("fecha")]
    public DateTime Fecha { get; set; }

    [JsonPropertyName("items")]
    public List<string> Items { get; set; } = new();

    [JsonPropertyName("categoriaInferida")]
    public string CategoriaInferida { get; set; } = string.Empty;
}
