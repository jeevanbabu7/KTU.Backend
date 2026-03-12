using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class GroupChat : AuditableEntity
{
    public Guid StudyGroupId { get; set; }
    public Guid UserId { get; set; }
    public string Message { get; set; } = string.Empty;

    // Navigation properties
    public virtual StudyGroup StudyGroup { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
