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
        ArgumentNullException.ThrowIfNull(request);

        Validate(request);
        var derivedZ = request.X - 1;
        var h1 = request.H * request.X + request.Y * derivedZ + request.HeatTreatmentAllowanceMm;
        var h2 = request.H * request.X + request.Y * derivedZ + request.Q + request.HeatTreatmentAllowanceMm;

        var tableValuesForH1 = _tableLookupService.GetValues(h1, request.D);
        var tableValuesForH2 = _tableLookupService.GetValues(h2, request.D);

        var workpieceHBase = h1 + tableValuesForH1.Allowance;
        var workpieceHWithSampleBase = h2 + tableValuesForH2.Allowance;
        var partOuterDiameter = request.D + request.HeatTreatmentAllowanceMm;
        var workpieceOuterDiameterBase = request.D + tableValuesForH1.Allowance + request.HeatTreatmentAllowanceMm;
        var workpieceOuterDiameterWithSampleBase = request.D + tableValuesForH2.Allowance + request.HeatTreatmentAllowanceMm;
        var partInnerDiameter = request.d - request.HeatTreatmentAllowanceMm;
        var workpieceInnerDiameterBase = partInnerDiameter - tableValuesForH1.Allowance;
        var workpieceInnerDiameterWithSampleBase = partInnerDiameter - tableValuesForH2.Allowance;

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
            Allowance = tableValuesForH1.Allowance,
            LimitDeviation = tableValuesForH1.LimitDeviation,
            WorkpieceHBase = workpieceHBase,
            WorkpieceHDelta = tableValuesForH1.LimitDeviation,
            WorkpieceHWithSampleBase = workpieceHWithSampleBase,
            WorkpieceHWithSampleDelta = tableValuesForH2.LimitDeviation,
            PartOuterDiameter = partOuterDiameter,
            WorkpieceOuterDiameterBase = workpieceOuterDiameterBase,
            WorkpieceOuterDiameterDelta = tableValuesForH1.LimitDeviation,
            WorkpieceOuterDiameterWithSampleBase = workpieceOuterDiameterWithSampleBase,
            WorkpieceOuterDiameterWithSampleDelta = tableValuesForH2.LimitDeviation,
            PartInnerDiameter = partInnerDiameter,
            WorkpieceInnerDiameterBase = workpieceInnerDiameterBase,
            WorkpieceInnerDiameterDelta = tableValuesForH1.LimitDeviation * 3,
            WorkpieceInnerDiameterWithSampleBase = workpieceInnerDiameterWithSampleBase,
            WorkpieceInnerDiameterWithSampleDelta = tableValuesForH2.LimitDeviation * 3,
            Recommendation = BuildRecommendation(request),
            MassWithoutSample = BuildMassCalculation(
                workpieceOuterDiameterBase,
                tableValuesForH1.LimitDeviation,
                workpieceHBase,
                tableValuesForH1.LimitDeviation,
                workpieceInnerDiameterBase,
                tableValuesForH1.LimitDeviation * 3),
            MassWithSample = BuildMassCalculation(
                workpieceOuterDiameterWithSampleBase,
                tableValuesForH2.LimitDeviation,
                workpieceHWithSampleBase,
                tableValuesForH2.LimitDeviation,
                workpieceInnerDiameterWithSampleBase,
                tableValuesForH2.LimitDeviation * 3),
            Drawing = BuildDrawing(
                workpieceOuterDiameterBase,
                workpieceInnerDiameterBase,
                workpieceHBase,
                workpieceOuterDiameterWithSampleBase,
                workpieceInnerDiameterWithSampleBase,
                workpieceHWithSampleBase)
        };
    }

    private static RingMassCalculation BuildMassCalculation(
        int outerDiameterBase,
        int outerDiameterDelta,
        int heightBase,
        int heightDelta,
        int innerDiameterBase,
        int innerDiameterDelta)
    {
        var outerNominal = BuildMassPoint(outerDiameterBase, heightBase);
        var outerMaximum = BuildMassPoint(outerDiameterBase + outerDiameterDelta, heightBase + heightDelta);
        var innerNominal = BuildMassPoint(innerDiameterBase, heightBase);
        var innerMaximum = BuildMassPoint(innerDiameterBase - innerDiameterDelta, heightBase + heightDelta);

        return new RingMassCalculation
        {
            OuterNominal = outerNominal,
            OuterMaximum = outerMaximum,
            InnerNominal = innerNominal,
            InnerMaximum = innerMaximum,
            RingNominal = outerNominal.Mass - innerNominal.Mass,
            RingMaximum = outerMaximum.Mass - innerMaximum.Mass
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

        if (request.X < 1)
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

    private static RingDrawing BuildDrawing(
        int outerDiameterWithoutSampleMm,
        int innerDiameterWithoutSampleMm,
        int heightWithoutSampleMm,
        int outerDiameterWithSampleMm,
        int innerDiameterWithSampleMm,
        int heightWithSampleMm)
    {
        return new RingDrawing
        {
            WithoutSample = BuildDrawingScenario(
                outerDiameterWithoutSampleMm,
                innerDiameterWithoutSampleMm,
                heightWithoutSampleMm),
            WithSample = BuildDrawingScenario(
                outerDiameterWithSampleMm,
                innerDiameterWithSampleMm,
                heightWithSampleMm)
        };
    }

    private static ForgingDrawingScenario BuildDrawingScenario(int outerDiameterMm, int innerDiameterMm, int heightMm)
    {
        const int viewBoxWidth = 420;
        const int viewBoxHeight = 300;
        const int horizontalPadding = 96;
        const int verticalPadding = 36;

        var horizontalScale = (double)(viewBoxWidth - (2 * horizontalPadding)) / heightMm;
        var verticalScale = (double)(viewBoxHeight - (2 * verticalPadding)) / outerDiameterMm;
        var scale = Math.Min(horizontalScale, verticalScale);
        var centerX = viewBoxWidth / 2;
        var centerY = viewBoxHeight / 2;

        return new ForgingDrawingScenario
        {
            OuterDiameterMm = outerDiameterMm,
            InnerDiameterMm = innerDiameterMm,
            HeightMm = heightMm,
            ViewBoxWidth = viewBoxWidth,
            ViewBoxHeight = viewBoxHeight,
            CenterX = centerX,
            CenterY = centerY,
            HalfHeight = (int)Math.Round((heightMm * scale) / 2d, MidpointRounding.AwayFromZero),
            OuterHalfDiameter = (int)Math.Round((outerDiameterMm * scale) / 2d, MidpointRounding.AwayFromZero),
            InnerHalfDiameter = (int)Math.Round((innerDiameterMm * scale) / 2d, MidpointRounding.AwayFromZero)
        };
    }

    private static RingMassPoint BuildMassPoint(int diameterMm, int heightMm)
    {
        const decimal pi = 3.1415926535897932384626433833m;

        var radiusMm = diameterMm / 2m;
        var volume = pi * radiusMm * radiusMm * heightMm;

        return new RingMassPoint
        {
            Diameter = diameterMm,
            Radius = radiusMm,
            Height = heightMm,
            Volume = volume,
            Mass = volume * 0.78m / 100000000m
        };
    }
}
