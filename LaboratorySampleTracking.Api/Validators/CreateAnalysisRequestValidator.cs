using FluentValidation;
using LaboratorySampleTracking.Api.DTOs;

namespace LaboratorySampleTracking.Api.Validators;

public class CreateAnalysisRequestValidator : AbstractValidator<CreateAnalysisRequestDto>
{
    public CreateAnalysisRequestValidator()
    {
        RuleFor(request => request.CompanyName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100);

        RuleFor(request => request.SampleName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100);

        RuleFor(request => request.SampleType)
            .Must(type => new[] { "Food", "Water", "Soil" }.Contains(type))
            .WithMessage("Sample type must be Food, Water or Soil.");

        RuleFor(request => request.SamplingDate)
            .NotEmpty()
            .Must(date => date.Date <= DateTime.UtcNow.Date)
            .WithMessage("Sampling date cannot be in the future.");
    }
}