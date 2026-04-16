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
        var derivedZ = request.X - 1;
        var h1 = request.H * request.X + request.Y * derivedZ + request.HeatTreatmentAllowanceMm;
        var h2 = request.H * request.X + request.Y * derivedZ + request.Q + request.HeatTreatmentAllowanceMm;

        var tableValues1 = _tableLookupService.GetValues(h1, request.D);
        var tableValues2 = _tableLookupService.GetValues(h2, request.D);

        var workpieceHBase = h1 + tableValues1.Allowance;
        var workpieceHWithSampleBase = h2 + tableValues2.Allowance;
        var partOuterDiameter = request.D + request.HeatTreatmentAllowanceMm;
        var workpieceOuterDiameterBase = request.D + tableValues1.Allowance + request.HeatTreatmentAllowanceMm;
        var workpieceOuterDiameterWithSampleBase = request.D + tableValues2.Allowance + request.HeatTreatmentAllowanceMm;
        var partInnerDiameter = request.d - request.HeatTreatmentAllowanceMm;
        var workpieceInnerDiameterBase = partInnerDiameter - tableValues1.Allowance;
        var workpieceInnerDiameterWithSampleBase = partInnerDiameter - tableValues2.Allowance;

        if (partInnerDiameter <= 0)
        {
            throw new ArgumentException(
                "Внутренний диаметр детали после учета напуска на ПО должен оставаться положительным.");
        }

        if (workpieceInnerDiameterBase <= 0)
        {
            throw new ArgumentException(
                "Внутренний диаметр заготовки после учета припуска должен оставаться положительным.");
        }

        return new RingCalculationResult
        {
            H1 = h1,
            H2 = h2,
            Allowance = tableValues1.Allowance,
            LimitDeviation = tableValues1.LimitDeviation,
            WorkpieceHBase = workpieceHBase,
            WorkpieceHDelta = tableValues1.LimitDeviation,
            WorkpieceHWithSampleBase = workpieceHWithSampleBase,
            WorkpieceHWithSampleDelta = tableValues2.LimitDeviation,
            PartOuterDiameter = partOuterDiameter,
            WorkpieceOuterDiameterBase = workpieceOuterDiameterBase,
            WorkpieceOuterDiameterDelta = tableValues1.LimitDeviation,
            WorkpieceOuterDiameterWithSampleBase = workpieceOuterDiameterWithSampleBase,
            WorkpieceOuterDiameterWithSampleDelta = tableValues2.LimitDeviation,
            PartInnerDiameter = partInnerDiameter,
            WorkpieceInnerDiameterBase = workpieceInnerDiameterBase,
            WorkpieceInnerDiameterDelta = tableValues1.LimitDeviation * 3,
            WorkpieceInnerDiameterWithSampleBase = workpieceInnerDiameterWithSampleBase,
            WorkpieceInnerDiameterWithSampleDelta = tableValues2.LimitDeviation * 3,
            Recommendation = BuildRecommendation(request),
            Drawing = BuildDrawing(partOuterDiameter, partInnerDiameter)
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

        if (request.X - 1 < 0)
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
        if (request.HeatTreatmentAllowanceMm > 10)
        {
            return "Проверьте, что увеличенный напуск на ТО соответствует технологическому маршруту.";
        }

        if (request.Q > 1)
        {
            return "Используйте более консервативную подачу, так как параметр Q повышен.";
        }

        return "Параметры находятся в базовом диапазоне расчета.";
    }

    private static RingDrawing BuildDrawing(int outerDiameterMm, int innerDiameterMm)
    {
        const int viewBoxSize = 320;
        const int padding = 24;
        var scale = (double)(viewBoxSize - (2 * padding)) / outerDiameterMm;
        var center = viewBoxSize / 2m;

        return new RingDrawing
        {
            OuterDiameterMm = outerDiameterMm,
            InnerDiameterMm = innerDiameterMm,
            ViewBoxSize = viewBoxSize,
            Center = (int)center,
            OuterRadius = (int)Math.Round((outerDiameterMm * scale) / 2d, MidpointRounding.AwayFromZero),
            InnerRadius = (int)Math.Round((innerDiameterMm * scale) / 2d, MidpointRounding.AwayFromZero)
        };
    }
}
