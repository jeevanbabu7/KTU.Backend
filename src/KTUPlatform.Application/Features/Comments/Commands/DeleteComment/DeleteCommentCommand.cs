using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Comments.Commands.DeleteComment;

public class DeleteCommentCommand : IRequest<Result<bool>>
{
    public Guid CommentId { get; set; }
}
