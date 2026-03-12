using FluentValidation;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.CreateStudyGroup;

public class CreateStudyGroupCommandValidator : AbstractValidator<CreateStudyGroupCommand>
{
    public CreateStudyGroupCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId is required.");

        RuleFor(x => x.MaxMembers)
            .GreaterThan(0)
            .WithMessage("MaxMembers must be greater than 0.")
            .LessThanOrEqualTo(100)
            .WithMessage("MaxMembers must not exceed 100.");
    }
}
