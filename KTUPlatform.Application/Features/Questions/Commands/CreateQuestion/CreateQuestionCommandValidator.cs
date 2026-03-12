using FluentValidation;

namespace KTUPlatform.Application.Features.Questions.Commands.CreateQuestion;

public class CreateQuestionCommandValidator : AbstractValidator<CreateQuestionCommand>
{
    public CreateQuestionCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required.")
            .MinimumLength(20)
            .WithMessage("Content must be at least 20 characters.")
            .MaximumLength(10000)
            .WithMessage("Content must not exceed 10000 characters.");

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId is required.");

        RuleFor(x => x.Tags)
            .Must(tags => tags == null || tags.Count <= 5)
            .WithMessage("A question cannot have more than 5 tags.");

        RuleForEach(x => x.Tags)
            .NotEmpty()
            .WithMessage("Tag name cannot be empty.")
            .MaximumLength(50)
            .WithMessage("Tag name must not exceed 50 characters.");
    }
}
