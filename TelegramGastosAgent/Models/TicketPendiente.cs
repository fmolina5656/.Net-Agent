namespace TelegramGastosAgent.Models;

public class TicketPendiente
{
    public decimal Monto { get; set; }
    public string Comercio { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Items { get; set; } = string.Empty;
    public string? ImagenRef { get; set; }
}
