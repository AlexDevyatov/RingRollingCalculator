namespace WebApplication1.Application.Services;

public sealed class JsonTableLookupService : ITableLookupService
{
    private readonly ParameterTableDefinition _allowances;
    private readonly ParameterTableDefinition _limitDeviations;

    public JsonTableLookupService(ParameterTablesDefinition tables)
    {
        ArgumentNullException.ThrowIfNull(tables);

        _allowances = tables.Allowances;
        _limitDeviations = tables.LimitDeviations;
        ValidateTables();
    }

    public TableLookupResult GetValues(int h, int d)
    {
        return new TableLookupResult
        {
            Allowance = GetValue(_allowances, h, d, "припусков"),
            LimitDeviation = GetValue(_limitDeviations, h, d, "предельных отклонений")
        };
    }

    private static int GetValue(ParameterTableDefinition table, int h, int d, string tableName)
    {
        var row = table.Rows.FirstOrDefault(candidate => candidate.H.Contains(h));
        if (row is null)
        {
            throw new ArgumentException($"Значение H={h} не попадает в диапазоны таблицы {tableName}.");
        }

        var cell = row.Cells.FirstOrDefault(candidate => candidate.D.Contains(d));
        if (cell is null)
        {
            throw new ArgumentException($"Значение D={d} не попадает в диапазоны таблицы {tableName}.");
        }

        return cell.Value;
    }

    private void ValidateTables()
    {
        ValidateTable(_allowances, "припусков");
        ValidateTable(_limitDeviations, "предельных отклонений");
    }

    private static void ValidateTable(ParameterTableDefinition table, string tableName)
    {
        if (table.Rows.Count == 0)
        {
            throw new InvalidOperationException($"Таблица {tableName} не содержит строк.");
        }

        EnsureRangesDoNotOverlap(
            table.Rows.Select(row => row.H).ToList(),
            $"H таблицы {tableName}");

        var expectedColumns = table.Rows[0].Cells.Select(cell => cell.D).ToList();
        if (expectedColumns.Count == 0)
        {
            throw new InvalidOperationException($"Таблица {tableName} не содержит столбцов.");
        }

        EnsureRangesDoNotOverlap(expectedColumns, $"D таблицы {tableName}");

        foreach (var row in table.Rows)
        {
            if (row.Cells.Count != expectedColumns.Count)
            {
                throw new InvalidOperationException($"Все строки таблицы {tableName} должны содержать одинаковое количество столбцов.");
            }

            EnsureRangesDoNotOverlap(row.Cells.Select(cell => cell.D).ToList(), $"D таблицы {tableName}");

            for (var index = 0; index < expectedColumns.Count; index++)
            {
                var actual = row.Cells[index].D;
                var expected = expectedColumns[index];
                if (actual.Min != expected.Min || actual.Max != expected.Max)
                {
                    throw new InvalidOperationException($"Столбцы D должны быть одинаковыми во всех строках таблицы {tableName}.");
                }
            }
        }
    }

    private static void EnsureRangesDoNotOverlap(IReadOnlyList<ParameterRangeDefinition> ranges, string parameterName)
    {
        foreach (var range in ranges)
        {
            if (range.Min > range.Max)
            {
                throw new InvalidOperationException($"Диапазон {parameterName} задан некорректно: {range.Min}-{range.Max}.");
            }
        }

        var orderedRanges = ranges
            .OrderBy(range => range.Min)
            .ThenBy(range => range.Max)
            .ToList();

        for (var index = 1; index < orderedRanges.Count; index++)
        {
            var previous = orderedRanges[index - 1];
            var current = orderedRanges[index];
            if (current.Min <= previous.Max)
            {
                throw new InvalidOperationException(
                    $"Диапазоны {parameterName} пересекаются: {previous.Min}-{previous.Max} и {current.Min}-{current.Max}.");
            }
        }
    }
}
