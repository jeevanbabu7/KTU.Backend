using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.Questions.Commands.DeleteQuestion;

public class DeleteQuestionCommand : IRequest<Result<bool>>
{
    public Guid QuestionId { get; set; }
}
