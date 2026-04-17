namespace WebApplication1.Domain.Models;

public sealed class RingMassCalculation
{
    public RingMassPoint OuterNominal { get; init; } = new();

    public RingMassPoint OuterMaximum { get; init; } = new();

    public RingMassPoint InnerNominal { get; init; } = new();

    public RingMassPoint InnerMaximum { get; init; } = new();

    public decimal RingNominal { get; init; }

    public decimal RingMaximum { get; init; }
}
