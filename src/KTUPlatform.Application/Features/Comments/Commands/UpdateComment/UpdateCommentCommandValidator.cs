using FluentValidation;

namespace KTUPlatform.Application.Features.Comments.Commands.UpdateComment;

public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    public UpdateCommentCommandValidator()
    {
        RuleFor(v => v.CommentId)
            .NotEmpty().WithMessage("CommentId is required");

        RuleFor(v => v.Content)
            .NotEmpty().WithMessage("Content is required")
            .MaximumLength(2000).WithMessage("Content cannot exceed 2000 characters");
    }
}
