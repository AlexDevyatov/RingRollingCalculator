using WebApplication1.Application.Services;
using WebApplication1.Domain.Models;
using Xunit;

namespace WebApplication1.Tests;

public sealed class CalculationServiceTests
{
    private readonly CalculationService _service = new();

    [Fact]
    public void Calculate_ReturnsExpectedDerivedValues()
    {
        var result = _service.Calculate(new RingCalculationRequest
        {
            InitialOuterDiameterMm = 500m,
            InitialInnerDiameterMm = 220m,
            FinalOuterDiameterMm = 650m,
            HeightMm = 120m,
            WallThicknessMm = 95m,
            MaterialCoefficient = 1.05m
        });

        Assert.Equal(460m, result.FinalInnerDiameterMm);
        Assert.Equal(555m, result.AverageDiameterMm);
        Assert.Equal(32.14m, result.RadialReductionPercent);
        Assert.True(result.EstimatedVolumeMm3 > 0m);
        Assert.Equal("Parameters are within the baseline rolling window.", result.Recommendation);
        Assert.Equal(160m, result.Drawing.Center);
        Assert.True(result.Drawing.OuterRadius > result.Drawing.InnerRadius);
    }

    [Fact]
    public void Calculate_ThrowsForInvalidGeometry()
    {
        Assert.Throws<ArgumentException>(() => _service.Calculate(new RingCalculationRequest
        {
            InitialOuterDiameterMm = 400m,
            InitialInnerDiameterMm = 220m,
            FinalOuterDiameterMm = 160m,
            HeightMm = 100m,
            WallThicknessMm = 90m,
            MaterialCoefficient = 1m
        }));
    }
}
