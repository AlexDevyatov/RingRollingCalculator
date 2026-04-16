namespace WebApplication1.Application.Services;

public sealed class ParameterTableDefinition
{
    public IReadOnlyList<ParameterTableRowDefinition> Rows { get; init; } = [];
}

public sealed class ParameterTablesDefinition
{
    public ParameterTableDefinition Allowances { get; init; } = new();

    public ParameterTableDefinition LimitDeviations { get; init; } = new();
}

public sealed class ParameterTableRowDefinition
{
    public ParameterRangeDefinition H { get; init; } = new();

    public IReadOnlyList<ParameterTableCellDefinition> Cells { get; init; } = [];
}

public sealed class ParameterTableCellDefinition
{
    public ParameterRangeDefinition D { get; init; } = new();

    public decimal Value { get; init; }
}

public sealed class ParameterRangeDefinition
{
    public decimal Min { get; init; }

    public decimal Max { get; init; }

    public bool Contains(decimal value) => value >= Min && value <= Max;
}

public sealed class TableLookupResult
{
    public decimal Allowance { get; init; }

    public decimal LimitDeviation { get; init; }
}
