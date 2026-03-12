using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Questions.Queries.SearchQuestions;

public class SearchQuestionsQuery : IRequest<Result<PaginatedList<QuestionDto>>>
{
    public string Keyword { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
