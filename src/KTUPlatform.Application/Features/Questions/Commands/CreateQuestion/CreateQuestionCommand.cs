using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Questions.Commands.CreateQuestion;

public class CreateQuestionCommand : IRequest<Result<QuestionDto>>
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public Guid? ModuleId { get; set; }
    public List<string> Tags { get; set; } = new();
}
