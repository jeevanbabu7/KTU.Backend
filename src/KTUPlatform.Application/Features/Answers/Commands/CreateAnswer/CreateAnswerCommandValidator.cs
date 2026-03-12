using FluentValidation;

namespace KTUPlatform.Application.Features.Answers.Commands.CreateAnswer;

public class CreateAnswerCommandValidator : AbstractValidator<CreateAnswerCommand>
{
    public CreateAnswerCommandValidator()
    {
        RuleFor(x => x.QuestionId)
            .NotEmpty()
            .WithMessage("QuestionId is required.");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required.")
            .MinimumLength(10)
            .WithMessage("Content must be at least 10 characters.")
            .MaximumLength(10000)
            .WithMessage("Content must not exceed 10000 characters.");
    }
}
