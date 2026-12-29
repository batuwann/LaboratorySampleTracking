using FluentValidation;
using LaboratorySampleTracking.Api.DTOs;

namespace LaboratorySampleTracking.Api.Validators;

public class CreateAnalysisUpdateValidator : AbstractValidator<CreateAnalysisUpdateDto>
{
    public CreateAnalysisUpdateValidator()
    {
        RuleFor(update => update.StageName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(update => update.MeasurementParameter)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(update => update.Note)
            .NotEmpty()
            .MaximumLength(500);
    }
}