namespace KTUPlatform.Application.Features.Questions.DTOs;

public class AnswerDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public Guid QuestionId { get; set; }
    public Guid UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public bool IsAccepted { get; set; }
    public int VoteCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
