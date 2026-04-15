using WebApplication1.Domain.Models;

namespace WebApplication1.Application.Services;

public sealed class CalculationService : ICalculationService
{
    public RingCalculationResult Calculate(RingCalculationRequest request)
    {
        Validate(request);

        var finalInnerDiameter = request.FinalOuterDiameterMm - (2m * request.WallThicknessMm);
        var averageDiameter = (request.FinalOuterDiameterMm + finalInnerDiameter) / 2m;
        var initialWallThickness = (request.InitialOuterDiameterMm - request.InitialInnerDiameterMm) / 2m;
        var radialReductionPercent = initialWallThickness == 0
            ? 0
            : ((initialWallThickness - request.WallThicknessMm) / initialWallThickness) * 100m;
        var estimatedVolume = Math.PI * (double)request.HeightMm *
                              (((double)request.FinalOuterDiameterMm / 2d * (double)request.FinalOuterDiameterMm / 2d) -
                               ((double)finalInnerDiameter / 2d * (double)finalInnerDiameter / 2d)) *
                              (double)request.MaterialCoefficient;

        return new RingCalculationResult
        {
            FinalInnerDiameterMm = decimal.Round(finalInnerDiameter, 2),
            AverageDiameterMm = decimal.Round(averageDiameter, 2),
            RadialReductionPercent = decimal.Round(radialReductionPercent, 2),
            EstimatedVolumeMm3 = decimal.Round((decimal)estimatedVolume, 2),
            Recommendation = BuildRecommendation(radialReductionPercent, request.MaterialCoefficient),
            Drawing = BuildDrawing(request.FinalOuterDiameterMm, finalInnerDiameter)
        };
    }

    private static void Validate(RingCalculationRequest request)
    {
        if (request.InitialOuterDiameterMm <= 0 ||
            request.InitialInnerDiameterMm < 0 ||
            request.FinalOuterDiameterMm <= 0 ||
            request.HeightMm <= 0 ||
            request.WallThicknessMm <= 0 ||
            request.MaterialCoefficient <= 0)
        {
            throw new ArgumentException("All input values must be positive.");
        }

        if (request.InitialOuterDiameterMm <= request.InitialInnerDiameterMm)
        {
            throw new ArgumentException("Initial outer diameter must exceed initial inner diameter.");
        }

        if (request.FinalOuterDiameterMm <= 2m * request.WallThicknessMm)
        {
            throw new ArgumentException("Final outer diameter must exceed twice the wall thickness.");
        }
    }

    private static string BuildRecommendation(decimal radialReductionPercent, decimal materialCoefficient)
    {
        if (radialReductionPercent < 15m)
        {
            return "Increase reduction to improve ring densification.";
        }

        if (materialCoefficient > 1.15m)
        {
            return "Use a conservative feed rate because the material coefficient is elevated.";
        }

        return "Parameters are within the baseline rolling window.";
    }

    private static RingDrawing BuildDrawing(decimal outerDiameterMm, decimal innerDiameterMm)
    {
        const decimal viewBoxSize = 320m;
        const decimal padding = 24m;
        var scale = (viewBoxSize - (2m * padding)) / outerDiameterMm;
        var center = viewBoxSize / 2m;

        return new RingDrawing
        {
            OuterDiameterMm = decimal.Round(outerDiameterMm, 2),
            InnerDiameterMm = decimal.Round(innerDiameterMm, 2),
            ViewBoxSize = viewBoxSize,
            Center = center,
            OuterRadius = decimal.Round((outerDiameterMm * scale) / 2m, 2),
            InnerRadius = decimal.Round((innerDiameterMm * scale) / 2m, 2)
        };
    }
}
