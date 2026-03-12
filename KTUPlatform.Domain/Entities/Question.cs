using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class Question : AuditableEntity, IAggregateRoot
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public Guid? ModuleId { get; set; }
    public Guid UserId { get; set; }
    public Guid? AcceptedAnswerId { get; set; }
    public int ViewCount { get; set; }
    public int VoteCount { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;
    public virtual Module? Module { get; set; }
    public virtual Answer? AcceptedAnswer { get; set; }
    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public virtual ICollection<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
