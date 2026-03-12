using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPaperById;

public class GetQuestionPaperByIdQuery : IRequest<Result<QuestionPaperDto>>
{
    public Guid QuestionPaperId { get; set; }
}
