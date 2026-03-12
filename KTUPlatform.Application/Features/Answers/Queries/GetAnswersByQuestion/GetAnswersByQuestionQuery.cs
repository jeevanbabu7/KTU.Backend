using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Answers.Queries.GetAnswersByQuestion;

public class GetAnswersByQuestionQuery : IRequest<Result<List<AnswerDto>>>
{
    public Guid QuestionId { get; set; }
}
