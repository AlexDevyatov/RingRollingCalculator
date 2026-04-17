namespace WebApplication1.Application.Contracts;

public sealed class MassCalculationDto
{
    public MassPointDto OuterNominal { get; init; } = new();

    public MassPointDto OuterMaximum { get; init; } = new();

    public MassPointDto InnerNominal { get; init; } = new();

    public MassPointDto InnerMaximum { get; init; } = new();

    public decimal RingNominal { get; init; }

    public decimal RingMaximum { get; init; }
}
