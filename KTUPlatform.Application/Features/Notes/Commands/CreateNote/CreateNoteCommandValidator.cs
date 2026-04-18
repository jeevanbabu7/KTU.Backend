using FluentValidation;

namespace KTUPlatform.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommandValidator : AbstractValidator<CreateNoteCommand>
{
    public CreateNoteCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId is required.");

        RuleFor(x => x)
            .Must(x => x.ModuleId.HasValue || (x.ModuleNumber.HasValue && x.ModuleNumber.Value > 0))
            .WithMessage("Module selection is required.");

        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("File is required.");

        RuleFor(x => x.File)
            .Must(file => file != null && file.Length > 0)
            .When(x => x.File != null)
            .WithMessage("File must not be empty.");
    }
}
