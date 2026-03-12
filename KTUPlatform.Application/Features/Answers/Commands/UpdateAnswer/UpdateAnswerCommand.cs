using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Answers.Commands.UpdateAnswer;

public class UpdateAnswerCommand : IRequest<Result<AnswerDto>>
{
    public Guid AnswerId { get; set; }
    public string Content { get; set; } = string.Empty;
}
