using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class StudyGroup : AuditableEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid SubjectId { get; set; }
    public int MaxMembers { get; set; }
    public Guid CreatorId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsPrivate { get; set; }

    // Navigation properties
    public virtual Subject Subject { get; set; } = null!;
    public virtual User Creator { get; set; } = null!;
    public virtual ICollection<StudyGroupMember> Members { get; set; } = new List<StudyGroupMember>();
    public virtual ICollection<GroupChat> GroupChats { get; set; } = new List<GroupChat>();
}
