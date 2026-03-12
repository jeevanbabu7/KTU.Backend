using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Comments.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Comments.Commands.UpdateComment;

public class UpdateCommentCommand : IRequest<Result<CommentDto>>
{
    public Guid CommentId { get; set; }
    public string Content { get; set; } = string.Empty;
}
