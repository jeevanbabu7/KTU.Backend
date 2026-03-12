using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.Questions.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.Questions.Queries.GetQuestionsBySubject;

public class GetQuestionsBySubjectQuery : IRequest<Result<PaginatedList<QuestionDto>>>
{
    public Guid SubjectId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
