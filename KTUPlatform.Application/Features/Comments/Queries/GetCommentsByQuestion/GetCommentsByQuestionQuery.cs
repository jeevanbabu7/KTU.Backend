using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Comments.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Comments.Queries.GetCommentsByQuestion;

public class GetCommentsByQuestionQuery : IRequest<Result<List<CommentDto>>>
{
    public Guid QuestionId { get; set; }
}
