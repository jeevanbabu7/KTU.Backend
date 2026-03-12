using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class StudyGroupMember : BaseEntity
{
    public Guid StudyGroupId { get; set; }
    public Guid UserId { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsModerator { get; set; }

    // Navigation properties
    public virtual StudyGroup StudyGroup { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
