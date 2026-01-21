using System.Threading;
using System.Threading.Tasks;
using OilSimulation.Domain.Models;

namespace OilSimulation.Application.Validation;

public interface IValidationService
{
    Task<ValidationResultDto> ValidateAsync(SimulationRequest request, CancellationToken cancellationToken);
}
