using KTUPlatform.Application.Common.Models;
using MediatR;

namespace KTUPlatform.Application.Features.QuestionPapers.Commands.DeleteQuestionPaper;

public class DeleteQuestionPaperCommand : IRequest<Result<bool>>
{
    public Guid QuestionPaperId { get; set; }
}
