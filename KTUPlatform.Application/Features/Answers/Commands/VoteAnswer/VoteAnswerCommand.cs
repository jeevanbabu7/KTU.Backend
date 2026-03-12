using KTUPlatform.Application.Common.Models;
using KTUPlatform.Domain.Entities;
using KTUPlatform.Domain.Enums;
using MediatR;

namespace KTUPlatform.Application.Features.Answers.Commands.VoteAnswer;

public class VoteAnswerCommand : IRequest<Result<string>>
{
    public Guid AnswerId { get; set; }
    public VoteType VoteType { get; set; }
}
