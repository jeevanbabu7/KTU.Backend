using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Questions.Queries.GetQuestionById;

public class GetQuestionByIdQuery : IRequest<Result<QuestionDto>>
{
    public Guid QuestionId { get; set; }
}
