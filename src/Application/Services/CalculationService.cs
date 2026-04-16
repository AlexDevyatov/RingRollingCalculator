using WebApplication1.Domain.Models;

namespace WebApplication1.Application.Services;

public sealed class CalculationService : ICalculationService
{
    private readonly ITableLookupService _tableLookupService;

    public CalculationService(ITableLookupService tableLookupService)
    {
        _tableLookupService = tableLookupService;
    }

    public RingCalculationResult Calculate(RingCalculationRequest request)
    {
        Validate(request);
        var derivedZ = request.X - 1m;
        var tableValues = _tableLookupService.GetValues(request.H, request.D);
        var h1 = (request.H * request.X) + (request.Y * derivedZ) + request.HeatTreatmentAllowanceMm;
        var h2 = (request.H * request.X) + (request.Y * derivedZ) + request.Q + request.HeatTreatmentAllowanceMm;

        var adjustedOuterDiameter = request.D + request.HeatTreatmentAllowanceMm;
        var adjustedInnerDiameter = request.d + request.HeatTreatmentAllowanceMm;
        var averageDiameter = (adjustedOuterDiameter + adjustedInnerDiameter) / 2m;
        var radialReductionPercent = adjustedOuterDiameter == 0
            ? 0
            : ((adjustedOuterDiameter - adjustedInnerDiameter) / adjustedOuterDiameter) * 100m;
        var processFactor = 1m + ((request.X + request.Y + derivedZ) / 100m);
        var estimatedVolume = Math.PI * (double)request.H *
                              (((double)adjustedOuterDiameter / 2d * (double)adjustedOuterDiameter / 2d) -
                               ((double)adjustedInnerDiameter / 2d * (double)adjustedInnerDiameter / 2d)) *
                              (double)processFactor *
                              (double)request.Q;

        return new RingCalculationResult
        {
            H1 = decimal.Round(h1, 2),
            H2 = decimal.Round(h2, 2),
            FinalInnerDiameterMm = decimal.Round(adjustedInnerDiameter, 2),
            AverageDiameterMm = decimal.Round(averageDiameter, 2),
            RadialReductionPercent = decimal.Round(radialReductionPercent, 2),
            EstimatedVolumeMm3 = decimal.Round((decimal)estimatedVolume, 2),
            Allowance = tableValues.Allowance,
            LimitDeviation = tableValues.LimitDeviation,
            Recommendation = BuildRecommendation(request),
            Drawing = BuildDrawing(adjustedOuterDiameter, adjustedInnerDiameter)
        };
    }

    private static void Validate(RingCalculationRequest request)
    {
        if (request.D <= 0 ||
            request.d <= 0 ||
            request.H <= 0 ||
            request.X < 1 ||
            request.Y <= 0 ||
            request.Q <= 0 ||
            request.HeatTreatmentAllowanceMm < 0)
        {
            throw new ArgumentException("Все входные значения должны быть положительными.");
        }

        if (request.X - 1m < 0)
        {
            throw new ArgumentException("Параметр x должен быть не меньше 1.");
        }

        if (request.D <= request.d)
        {
            throw new ArgumentException("Параметр D должен быть больше параметра d.");
        }

        if (request.d + request.HeatTreatmentAllowanceMm >= request.D + request.HeatTreatmentAllowanceMm)
        {
            throw new ArgumentException("Внутренний диаметр с учетом напуска должен оставаться меньше наружного.");
        }
    }

    private static string BuildRecommendation(RingCalculationRequest request)
    {
        if (request.HeatTreatmentAllowanceMm > 10m)
        {
            return "Проверьте, что увеличенный напуск на ТО соответствует технологическому маршруту.";
        }

        if (request.Q > 1.15m)
        {
            return "Используйте более консервативную подачу, так как параметр Q повышен.";
        }

        return "Параметры находятся в базовом диапазоне расчета.";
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
