using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using MediatR;

namespace KTUPlatform.Application.Features.QuestionPapers.Queries.GetQuestionPapersBySubject;

public class GetQuestionPapersBySubjectQuery : IRequest<Result<List<QuestionPaperDto>>>
{
    public Guid SubjectId { get; set; }
    public int? Year { get; set; }
    public string? ExamType { get; set; }
}
