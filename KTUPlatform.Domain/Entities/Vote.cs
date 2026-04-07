using KTUPlatform.Domain.Common;
using KTUPlatform.Domain.Enums;

namespace KTUPlatform.Domain.Entities;

public class Vote : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid? QuestionId { get; set; }
    public Guid? AnswerId { get; set; }
    public Guid? NoteId { get; set; }
    public VoteType Type { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Question? Question { get; set; }
    public virtual Answer? Answer { get; set; }
    public virtual Note? Note { get; set; }
}
