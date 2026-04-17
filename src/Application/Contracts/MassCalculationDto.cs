namespace WebApplication1.Application.Contracts;

public sealed class MassCalculationDto
{
    public double OuterNominal { get; init; }

    public double OuterMaximum { get; init; }

    public double InnerNominal { get; init; }

    public double InnerMaximum { get; init; }

    public double RingNominal { get; init; }

    public double RingMaximum { get; init; }
}
