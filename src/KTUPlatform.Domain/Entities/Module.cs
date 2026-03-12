using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class Module : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? OrderIndex { get; set; }
    public Guid SubjectId { get; set; }

    // Navigation properties
    public virtual Subject Subject { get; set; } = null!;
    public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual ICollection<ModuleChat> ModuleChats { get; set; } = new List<ModuleChat>();
}
