using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class Tag : BaseEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UsageCount { get; set; }

    // Navigation properties
    public virtual ICollection<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
}
