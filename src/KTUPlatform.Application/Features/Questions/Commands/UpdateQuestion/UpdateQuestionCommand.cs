using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Questions.Commands.UpdateQuestion;

public class UpdateQuestionCommand : IRequest<Result<QuestionDto>>
{
    public Guid QuestionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
