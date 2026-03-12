using FluentValidation;

namespace KTUPlatform.Application.Features.Answers.Commands.UpdateAnswer;

public class UpdateAnswerCommandValidator : AbstractValidator<UpdateAnswerCommand>
{
    public UpdateAnswerCommandValidator()
    {
        RuleFor(x => x.AnswerId)
            .NotEmpty()
            .WithMessage("AnswerId is required.");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required.")
            .MinimumLength(10)
            .WithMessage("Content must be at least 10 characters.")
            .MaximumLength(10000)
            .WithMessage("Content must not exceed 10000 characters.");
    }
}
