using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using OilSimulation.Domain.Models;

namespace OilSimulation.Application.Validation;

public sealed class SimulationValidationService : IValidationService
{
    private readonly IValidator<SimulationRequest> _validator;

    public SimulationValidationService(IValidator<SimulationRequest> validator)
    {
        _validator = validator;
    }

    public async Task<ValidationResultDto> ValidateAsync(
        SimulationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _validator.ValidateAsync(request, cancellationToken);
        var errors = result.Errors
            .Select(error => new ValidationErrorDto(
                error.PropertyName,
                error.ErrorCode,
                error.ErrorMessage))
            .ToList();

        return new ValidationResultDto(result.IsValid, errors);
    }
}
