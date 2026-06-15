using FluentValidation;

namespace UnitConversion.Application.Features.Conversion.Commands.Convert;

internal sealed class ConvertCommandValidator : AbstractValidator<ConvertCommand>
{
    public ConvertCommandValidator()
    {
        RuleFor(x => x.Value)
            .Must(v => !double.IsNaN(v) && !double.IsInfinity(v))
            .WithMessage("'Value' must be a finite number.");

        RuleFor(x => x.FromUnit)
            .NotEmpty()
            .WithMessage("'FromUnit' is required.")
            .MaximumLength(32);

        RuleFor(x => x.ToUnit)
            .NotEmpty()
            .WithMessage("'ToUnit' is required.")
            .MaximumLength(32);
    }
}
