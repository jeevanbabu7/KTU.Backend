using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Comments.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Comments.Commands.CreateComment;

public class CreateCommentCommand : IRequest<Result<CommentDto>>
{
    public string Content { get; set; } = string.Empty;
    public Guid? QuestionId { get; set; }
    public Guid? AnswerId { get; set; }
    public Guid? ParentCommentId { get; set; }
}
