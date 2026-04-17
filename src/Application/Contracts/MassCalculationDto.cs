namespace WebApplication1.Application.Contracts;

public sealed class MassCalculationDto
{
    public decimal OuterNominal { get; init; }

    public decimal OuterMaximum { get; init; }

    public decimal InnerNominal { get; init; }

    public decimal InnerMaximum { get; init; }

    public decimal RingNominal { get; init; }

    public decimal RingMaximum { get; init; }
}
