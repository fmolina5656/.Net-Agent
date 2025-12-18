using System.Text.Json;
using TelegramGastosAgent.Models;

namespace TelegramGastosAgent.Services;

public class GastosRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public GastosRepository(string filePath)
    {
        _filePath = filePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        EnsureFileExists();
    }

    private void EnsureFileExists()
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public async Task<List<Gasto>> GetAllAsync()
    {
        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<Gasto>>(json, _jsonOptions) ?? new List<Gasto>();
    }

    public async Task SaveAsync(Gasto gasto)
    {
        var gastos = await GetAllAsync();
        gastos.Add(gasto);
        var json = JsonSerializer.Serialize(gastos, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<List<Gasto>> GetByDateRangeAsync(DateTime desde, DateTime hasta)
    {
        var gastos = await GetAllAsync();
        return gastos.Where(g => g.Fecha.Date >= desde.Date && g.Fecha.Date <= hasta.Date).ToList();
    }

    public async Task<List<Gasto>> GetByCategoriaAsync(string categoria)
    {
        var gastos = await GetAllAsync();
        return gastos.Where(g => g.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public async Task<List<Gasto>> GetByDateRangeAndCategoriaAsync(DateTime desde, DateTime hasta, string categoria)
    {
        var gastos = await GetAllAsync();
        return gastos.Where(g =>
            g.Fecha.Date >= desde.Date &&
            g.Fecha.Date <= hasta.Date &&
            g.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    public async Task<List<Gasto>> SearchAsync(string query)
    {
        var gastos = await GetAllAsync();
        var lowerQuery = query.ToLower();

        return gastos.Where(g =>
            g.Comercio.ToLower().Contains(lowerQuery) ||
            g.Items.Any(i => i.ToLower().Contains(lowerQuery)) ||
            g.Categoria.ToLower().Contains(lowerQuery)
        ).ToList();
    }
}
