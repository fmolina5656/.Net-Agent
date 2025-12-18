namespace TelegramGastosAgent.Models;

public static class Categorias
{
    public const string Supermercado = "Supermercado";
    public const string Delivery = "Delivery";
    public const string Transporte = "Transporte";
    public const string Salud = "Salud";
    public const string Entretenimiento = "Entretenimiento";
    public const string Servicios = "Servicios";
    public const string Otros = "Otros";

    public static readonly List<string> Todas = new()
    {
        Supermercado,
        Delivery,
        Transporte,
        Salud,
        Entretenimiento,
        Servicios,
        Otros
    };
}
