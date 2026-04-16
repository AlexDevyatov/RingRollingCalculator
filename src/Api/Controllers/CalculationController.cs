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
        _calculationService = calculationService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CalculationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<CalculationResultDto> Post([FromBody] CalculationInputDto input)
    {
        try
        {
            var result = _calculationService.Calculate(new RingCalculationRequest
            {
                D = input.D,
                d = input.d,
                H = input.H,
                X = input.X,
                Y = input.Y,
                Q = input.Q,
                HeatTreatmentAllowanceMm = input.HeatTreatmentAllowanceMm
            });

            return Ok(new CalculationResultDto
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
                Drawing = new DrawingDto
                {
                    OuterDiameterMm = result.Drawing.OuterDiameterMm,
                    InnerDiameterMm = result.Drawing.InnerDiameterMm,
                    ViewBoxSize = result.Drawing.ViewBoxSize,
                    Center = result.Drawing.Center,
                    OuterRadius = result.Drawing.OuterRadius,
                    InnerRadius = result.Drawing.InnerRadius
                }
            });
        }
        catch (ArgumentException exception)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["input"] = [exception.Message]
            }));
        }
    }
}
