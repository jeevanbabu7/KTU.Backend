using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Answers.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Answers.Commands.CreateAnswer;

public class CreateAnswerCommand : IRequest<Result<AnswerDto>>
{
    public Guid QuestionId { get; set; }
    public string Content { get; set; } = string.Empty;
}
