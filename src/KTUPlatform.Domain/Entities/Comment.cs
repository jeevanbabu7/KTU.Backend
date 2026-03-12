using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class Comment : AuditableEntity
{
    public string Content { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public Guid? QuestionId { get; set; }
    public Guid? AnswerId { get; set; }
    public Guid? ParentCommentId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Question? Question { get; set; }
    public virtual Answer? Answer { get; set; }
    public virtual Comment? ParentComment { get; set; }
    public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
