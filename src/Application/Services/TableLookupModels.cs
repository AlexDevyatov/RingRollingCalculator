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

    public int Value { get; init; }
}

public sealed class ParameterRangeDefinition
{
    public int Min { get; init; }

    public int Max { get; init; }

    public bool Contains(int value) => value >= Min && value <= Max;
}

public sealed class TableLookupResult
{
    public int Allowance { get; init; }

    public int LimitDeviation { get; init; }
}
