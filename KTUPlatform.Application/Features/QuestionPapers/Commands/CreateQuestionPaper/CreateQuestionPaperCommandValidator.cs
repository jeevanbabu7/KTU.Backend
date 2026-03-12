using FluentValidation;

namespace KTUPlatform.Application.Features.QuestionPapers.Commands.CreateQuestionPaper;

public class CreateQuestionPaperCommandValidator : AbstractValidator<CreateQuestionPaperCommand>
{
    public CreateQuestionPaperCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId is required.");

        RuleFor(x => x.Year)
            .GreaterThan(1900)
            .WithMessage("Year must be greater than 1900.")
            .LessThanOrEqualTo(DateTime.UtcNow.Year + 1)
            .WithMessage("Year cannot be in the future.");

        RuleFor(x => x.Semester)
            .InclusiveBetween(1, 8)
            .WithMessage("Semester must be between 1 and 8.");

        RuleFor(x => x.ExamType)
            .NotEmpty()
            .WithMessage("ExamType is required.")
            .MaximumLength(50)
            .WithMessage("ExamType must not exceed 50 characters.");

        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("File is required.");

        RuleFor(x => x.File)
            .Must(file => file != null && file.Length > 0)
            .When(x => x.File != null)
            .WithMessage("File must not be empty.");
    }
}
