namespace WebApplication1.Domain.Models;

public sealed class RingCalculationResult
{
    public int H1 { get; init; }

    public int H2 { get; init; }

    public int Allowance { get; init; }

    public int LimitDeviation { get; init; }

    public int WorkpieceHBase { get; init; }

    public int WorkpieceHDelta { get; init; }

    public int WorkpieceHWithSampleBase { get; init; }

    public int WorkpieceHWithSampleDelta { get; init; }

    public int PartOuterDiameter { get; init; }

    public int WorkpieceOuterDiameterBase { get; init; }

    public int WorkpieceOuterDiameterDelta { get; init; }

    public int WorkpieceOuterDiameterWithSampleBase { get; init; }

    public int WorkpieceOuterDiameterWithSampleDelta { get; init; }

    public int PartInnerDiameter { get; init; }

    public int WorkpieceInnerDiameterBase { get; init; }

    public int WorkpieceInnerDiameterDelta { get; init; }

    public int WorkpieceInnerDiameterWithSampleBase { get; init; }

    public int WorkpieceInnerDiameterWithSampleDelta { get; init; }

    public string Recommendation { get; init; } = string.Empty;

    public RingMassCalculation MassWithoutSample { get; init; } = new();

    public RingMassCalculation MassWithSample { get; init; } = new();

    public RingDrawing Drawing { get; init; } = new();
}
