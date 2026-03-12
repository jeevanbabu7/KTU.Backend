using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class Answer : AuditableEntity
{
    public Guid QuestionId { get; set; }
    public Guid UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsAccepted { get; set; }
    public int VoteCount { get; set; }

    // Navigation properties
    public virtual Question Question { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
