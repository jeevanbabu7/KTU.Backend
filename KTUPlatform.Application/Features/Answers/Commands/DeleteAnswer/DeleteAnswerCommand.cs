using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Answers.Commands.DeleteAnswer;

public class DeleteAnswerCommand : IRequest<Result<string>>
{
    public Guid AnswerId { get; set; }
}
