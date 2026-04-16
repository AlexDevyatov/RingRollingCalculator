using System.Text.Json;
using WebApplication1.Application.Services;

namespace WebApplication1.Api;

internal static class ParameterTableLoader
{
    public static ParameterTablesDefinition Load(string contentRootPath)
    {
        var tableFilePath = Path.Combine(contentRootPath, "Data", "parameter-table.json");
        if (!File.Exists(tableFilePath))
        {
            throw new InvalidOperationException($"Не найден файл таблицы параметров: {tableFilePath}");
        }

        using var stream = File.OpenRead(tableFilePath);
        var table = JsonSerializer.Deserialize<ParameterTablesDefinition>(
            stream,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return table ?? throw new InvalidOperationException("Не удалось загрузить таблицу параметров из JSON.");
    }
}
