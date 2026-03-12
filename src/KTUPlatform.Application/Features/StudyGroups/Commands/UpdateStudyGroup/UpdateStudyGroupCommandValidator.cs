using FluentValidation;

namespace KTUPlatform.Application.Features.StudyGroups.Commands.UpdateStudyGroup;

public class UpdateStudyGroupCommandValidator : AbstractValidator<UpdateStudyGroupCommand>
{
    public UpdateStudyGroupCommandValidator()
    {
        RuleFor(x => x.GroupId)
            .NotEmpty()
            .WithMessage("GroupId is required.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));
    }
}
