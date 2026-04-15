using WebApplication1.Domain.Models;

namespace WebApplication1.Application.Services;

public interface ICalculationService
{
    RingCalculationResult Calculate(RingCalculationRequest request);
}
