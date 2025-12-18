namespace TelegramGastosAgent.Models;

public class ResumenGastos
{
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public decimal TotalGeneral { get; set; }
    public List<ResumenCategoria> Categorias { get; set; } = new();
}

public class ResumenCategoria
{
    public string Categoria { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public decimal Porcentaje { get; set; }
    public int CantidadGastos { get; set; }
}
