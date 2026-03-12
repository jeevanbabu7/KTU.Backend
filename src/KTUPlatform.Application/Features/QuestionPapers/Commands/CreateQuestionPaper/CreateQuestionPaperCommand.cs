using KTUPlatform.Application.Common.Models;
using KTUPlatform.Application.Features.QuestionPapers.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KTUPlatform.Application.Features.QuestionPapers.Commands.CreateQuestionPaper;

public class CreateQuestionPaperCommand : IRequest<Result<QuestionPaperDto>>
{
    public string Title { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public int Year { get; set; }
    public int Semester { get; set; }
    public string ExamType { get; set; } = string.Empty;
    public IFormFile File { get; set; } = null!;
}
