namespace KTUPlatform.Application.Features.Questions.DTOs;

public class QuestionDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public Guid? ModuleId { get; set; }
    public Guid UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public Guid? AcceptedAnswerId { get; set; }
    public int ViewCount { get; set; }
    public int AnswerCount { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<AnswerDto> Answers { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
