using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Questions.Commands.AcceptAnswer;

public class AcceptAnswerCommand : IRequest<Result<bool>>
{
    public Guid QuestionId { get; set; }
    public Guid AnswerId { get; set; }
}
