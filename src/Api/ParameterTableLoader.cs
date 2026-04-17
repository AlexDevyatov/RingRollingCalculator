using System.Text.Json;
using WebApplication1.Application.Services;

namespace WebApplication1.Api;

internal static class ParameterTableLoader
{
    public static ParameterTablesDefinition Load(string contentRootPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRootPath);

        var parameterTablePath = Path.Combine(contentRootPath, "Data", "parameter-table.json");
        if (!File.Exists(parameterTablePath))
        {
            throw new InvalidOperationException($"Не найден файл таблицы параметров: {parameterTablePath}");
        }

        using var stream = File.OpenRead(parameterTablePath);
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var table = JsonSerializer.Deserialize<ParameterTablesDefinition>(
            stream,
            jsonOptions);

        return table ?? throw new InvalidOperationException("Не удалось загрузить таблицу параметров из JSON.");
    }
}
