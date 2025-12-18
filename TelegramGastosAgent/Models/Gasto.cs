namespace TelegramGastosAgent.Models;

public class Gasto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime Fecha { get; set; }
    public string Comercio { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public List<string> Items { get; set; } = new();
    public string? ImagenRef { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
