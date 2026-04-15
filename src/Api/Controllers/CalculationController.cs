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
                InitialOuterDiameterMm = input.InitialOuterDiameterMm,
                InitialInnerDiameterMm = input.InitialInnerDiameterMm,
                FinalOuterDiameterMm = input.FinalOuterDiameterMm,
                HeightMm = input.HeightMm,
                WallThicknessMm = input.WallThicknessMm,
                MaterialCoefficient = input.MaterialCoefficient
            });

            return Ok(new CalculationResultDto
            {
                FinalInnerDiameterMm = result.FinalInnerDiameterMm,
                AverageDiameterMm = result.AverageDiameterMm,
                RadialReductionPercent = result.RadialReductionPercent,
                EstimatedVolumeMm3 = result.EstimatedVolumeMm3,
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
