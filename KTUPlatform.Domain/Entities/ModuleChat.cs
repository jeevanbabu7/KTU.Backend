using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class ModuleChat : AuditableEntity
{
    public Guid ModuleId { get; set; }
    public Guid UserId { get; set; }
    public string Message { get; set; } = string.Empty;

    // Navigation properties
    public virtual Module Module { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
