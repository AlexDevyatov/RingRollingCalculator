using WebApplication1.Application.Services;
using Xunit;

namespace WebApplication1.Tests;

public sealed class JsonTableLookupServiceTests
{
    [Fact]
    public void GetValue_ReturnsValueForMatchedRanges()
    {
        var service = new JsonTableLookupService(CreateTables());

        var result = service.GetValues(150m, 500m);

        Assert.Equal(11m, result.Allowance);
        Assert.Equal(111m, result.LimitDeviation);
    }

    [Fact]
    public void GetValue_ReturnsValueForBoundaryInNextRange()
    {
        var service = new JsonTableLookupService(CreateTables());

        var result = service.GetValues(151m, 501m);

        Assert.Equal(22m, result.Allowance);
        Assert.Equal(122m, result.LimitDeviation);
    }

    [Fact]
    public void GetValue_ThrowsWhenHIsOutsideOfDefinedRanges()
    {
        var service = new JsonTableLookupService(CreateTables());

        var exception = Assert.Throws<ArgumentException>(() => service.GetValues(99m, 500m));

        Assert.Contains("H=99", exception.Message);
    }

    [Fact]
    public void Constructor_ThrowsWhenRangesOverlap()
    {
        var overlappingTables = new ParameterTablesDefinition
        {
            Allowances = new ParameterTableDefinition
            {
                Rows =
                [
                    new ParameterTableRowDefinition
                    {
                        H = new ParameterRangeDefinition { Min = 100m, Max = 150m },
                        Cells =
                        [
                            new ParameterTableCellDefinition
                            {
                                D = new ParameterRangeDefinition { Min = 0m, Max = 500m },
                                Value = 1m
                            }
                        ]
                    },
                    new ParameterTableRowDefinition
                    {
                        H = new ParameterRangeDefinition { Min = 150m, Max = 200m },
                        Cells =
                        [
                            new ParameterTableCellDefinition
                            {
                                D = new ParameterRangeDefinition { Min = 0m, Max = 500m },
                                Value = 2m
                            }
                        ]
                    }
                ]
            },
            LimitDeviations = CreateSimpleTable(100m)
        };

        Assert.Throws<InvalidOperationException>(() => new JsonTableLookupService(overlappingTables));
    }

    private static ParameterTablesDefinition CreateTables()
    {
        return new ParameterTablesDefinition
        {
            Allowances = CreateSimpleTable(10m),
            LimitDeviations = CreateSimpleTable(110m)
        };
    }

    private static ParameterTableDefinition CreateSimpleTable(decimal baseValue)
    {
        return new ParameterTableDefinition
        {
            Rows =
            [
                new ParameterTableRowDefinition
                {
                    H = new ParameterRangeDefinition { Min = 100m, Max = 150m },
                    Cells =
                    [
                        new ParameterTableCellDefinition
                        {
                            D = new ParameterRangeDefinition { Min = 0m, Max = 500m },
                            Value = baseValue + 1m
                        },
                        new ParameterTableCellDefinition
                        {
                            D = new ParameterRangeDefinition { Min = 501m, Max = 630m },
                            Value = baseValue + 2m
                        }
                    ]
                },
                new ParameterTableRowDefinition
                {
                    H = new ParameterRangeDefinition { Min = 151m, Max = 200m },
                    Cells =
                    [
                        new ParameterTableCellDefinition
                        {
                            D = new ParameterRangeDefinition { Min = 0m, Max = 500m },
                            Value = baseValue + 11m
                        },
                        new ParameterTableCellDefinition
                        {
                            D = new ParameterRangeDefinition { Min = 501m, Max = 630m },
                            Value = baseValue + 12m
                        }
                    ]
                }
            ]
        };
    }
}
