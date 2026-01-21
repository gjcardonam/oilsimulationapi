using System.Collections.Generic;

namespace OilSimulation.Application.Validation;

public sealed record ValidationResultDto(
    bool IsValid,
    IReadOnlyList<ValidationErrorDto> Errors);

public sealed record ValidationErrorDto(
    string PropertyPath,
    string ErrorCode,
    string Message);
