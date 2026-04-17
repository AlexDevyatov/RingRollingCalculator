using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.Contracts;
using WebApplication1.Application.Services;
using WebApplication1.Domain.Models;

namespace WebApplication1.Api.Controllers;

[ApiController]
[Route("api/calculate")]
public sealed class CalculationController : ControllerBase
{
    private readonly ICalculationService _calculationService;

    public CalculationController(ICalculationService calculationService)
    {
        ArgumentNullException.ThrowIfNull(calculationService);

        _calculationService = calculationService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CalculationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<CalculationResultDto> Post([FromBody] CalculationInputDto input)
    {
        try
        {
            var result = _calculationService.Calculate(ToRequest(input));

            return Ok(ToResultDto(result));
        }
        catch (ArgumentException exception)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["input"] = [exception.Message]
            }));
        }
    }

    private static RingCalculationRequest ToRequest(CalculationInputDto input)
    {
        return new RingCalculationRequest
        {
            D = input.D,
            d = input.d,
            H = input.H,
            X = input.X,
            Y = input.Y,
            Q = input.Q,
            HeatTreatmentAllowanceMm = input.HeatTreatmentAllowanceMm
        };
    }

    private static CalculationResultDto ToResultDto(RingCalculationResult result)
    {
        return new CalculationResultDto
        {
            H1 = result.H1,
            H2 = result.H2,
            Allowance = result.Allowance,
            LimitDeviation = result.LimitDeviation,
            WorkpieceHBase = result.WorkpieceHBase,
            WorkpieceHDelta = result.WorkpieceHDelta,
            WorkpieceHWithSampleBase = result.WorkpieceHWithSampleBase,
            WorkpieceHWithSampleDelta = result.WorkpieceHWithSampleDelta,
            PartOuterDiameter = result.PartOuterDiameter,
            WorkpieceOuterDiameterBase = result.WorkpieceOuterDiameterBase,
            WorkpieceOuterDiameterDelta = result.WorkpieceOuterDiameterDelta,
            WorkpieceOuterDiameterWithSampleBase = result.WorkpieceOuterDiameterWithSampleBase,
            WorkpieceOuterDiameterWithSampleDelta = result.WorkpieceOuterDiameterWithSampleDelta,
            PartInnerDiameter = result.PartInnerDiameter,
            WorkpieceInnerDiameterBase = result.WorkpieceInnerDiameterBase,
            WorkpieceInnerDiameterDelta = result.WorkpieceInnerDiameterDelta,
            WorkpieceInnerDiameterWithSampleBase = result.WorkpieceInnerDiameterWithSampleBase,
            WorkpieceInnerDiameterWithSampleDelta = result.WorkpieceInnerDiameterWithSampleDelta,
            Recommendation = result.Recommendation,
            MassWithoutSample = ToMassDto(result.MassWithoutSample),
            MassWithSample = ToMassDto(result.MassWithSample),
            Drawing = ToDrawingDto(result.Drawing)
        };
    }

    private static MassCalculationDto ToMassDto(RingMassCalculation calculation)
    {
        return new MassCalculationDto
        {
            OuterNominal = ToMassPointDto(calculation.OuterNominal),
            OuterMaximum = ToMassPointDto(calculation.OuterMaximum),
            InnerNominal = ToMassPointDto(calculation.InnerNominal),
            InnerMaximum = ToMassPointDto(calculation.InnerMaximum),
            RingNominal = calculation.RingNominal,
            RingMaximum = calculation.RingMaximum
        };
    }

    private static MassPointDto ToMassPointDto(RingMassPoint point)
    {
        return new MassPointDto
        {
            Diameter = point.Diameter,
            Radius = point.Radius,
            Height = point.Height,
            Volume = point.Volume,
            Mass = point.Mass
        };
    }

    private static DrawingDto ToDrawingDto(RingDrawing drawing)
    {
        return new DrawingDto
        {
            OuterDiameterMm = drawing.OuterDiameterMm,
            InnerDiameterMm = drawing.InnerDiameterMm,
            ViewBoxSize = drawing.ViewBoxSize,
            Center = drawing.Center,
            OuterRadius = drawing.OuterRadius,
            InnerRadius = drawing.InnerRadius
        };
    }
}
