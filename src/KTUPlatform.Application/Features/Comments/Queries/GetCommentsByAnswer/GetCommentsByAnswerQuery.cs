using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Comments.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Comments.Queries.GetCommentsByAnswer;

public class GetCommentsByAnswerQuery : IRequest<Result<List<CommentDto>>>
{
    public Guid AnswerId { get; set; }
}
