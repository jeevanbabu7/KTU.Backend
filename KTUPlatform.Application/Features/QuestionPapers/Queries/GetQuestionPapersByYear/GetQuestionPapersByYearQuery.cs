using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPapersByYear;

public class GetQuestionPapersByYearQuery : IRequest<Result<List<QuestionPaperDto>>>
{
    public int Year { get; set; }
}
