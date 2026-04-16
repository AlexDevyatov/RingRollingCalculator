using WebApplication1.Application.Services;
using WebApplication1.Domain.Models;
using Xunit;

namespace WebApplication1.Tests;

public sealed class CalculationServiceTests
{
    private readonly CalculationService _service = new(new StubTableLookupService());

    [Fact]
    public void Calculate_ReturnsExpectedDerivedValues()
    {
        var result = _service.Calculate(new RingCalculationRequest
        {
            D = 650m,
            d = 460m,
            H = 120m,
            X = 8m,
            Y = 6m,
            Q = 1.05m,
            HeatTreatmentAllowanceMm = 5m
        });

        Assert.Equal(1007m, result.H1);
        Assert.Equal(1008.05m, result.H2);
        Assert.Equal(465m, result.FinalInnerDiameterMm);
        Assert.Equal(560m, result.AverageDiameterMm);
        Assert.Equal(29.01m, result.RadialReductionPercent);
        Assert.True(result.EstimatedVolumeMm3 > 0m);
        Assert.Equal(42.5m, result.Allowance);
        Assert.Equal(1.5m, result.LimitDeviation);
        Assert.Equal("Параметры находятся в базовом диапазоне расчета.", result.Recommendation);
        Assert.Equal(160m, result.Drawing.Center);
        Assert.True(result.Drawing.OuterRadius > result.Drawing.InnerRadius);
    }

    [Fact]
    public void Calculate_ThrowsForInvalidGeometry()
    {
        Assert.Throws<ArgumentException>(() => _service.Calculate(new RingCalculationRequest
        {
            D = 400m,
            d = 420m,
            H = 100m,
            X = 5m,
            Y = 5m,
            Q = 1m,
            HeatTreatmentAllowanceMm = 0m
        }));
    }

    private sealed class StubTableLookupService : ITableLookupService
    {
        public TableLookupResult GetValues(decimal h, decimal d)
        {
            if (h == 120m && d == 650m)
            {
                return new TableLookupResult
                {
                    Allowance = 42.5m,
                    LimitDeviation = 1.5m
                };
            }

            return new TableLookupResult();
        }
    }
}
