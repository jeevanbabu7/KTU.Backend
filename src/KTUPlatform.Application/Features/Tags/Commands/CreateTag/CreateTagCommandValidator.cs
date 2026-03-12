using FluentValidation;

namespace KTUPlatform.Application.Features.Tags.Commands.CreateTag;

public class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
{
    public CreateTagCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Tag name is required")
            .MaximumLength(50).WithMessage("Tag name cannot exceed 50 characters")
            .Matches("^[a-zA-Z0-9-]+$").WithMessage("Tag name can only contain letters, numbers, and hyphens");

        RuleFor(v => v.Description)
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");
    }
}
