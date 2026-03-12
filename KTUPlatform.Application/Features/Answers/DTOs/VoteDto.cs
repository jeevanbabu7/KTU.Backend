namespace KTUPlatform.Application.Features.Answers.DTOs;

public class VoteDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int Type { get; set; }
    public DateTime CreatedAt { get; set; }
}
