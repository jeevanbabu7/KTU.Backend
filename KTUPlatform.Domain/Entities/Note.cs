using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class Note : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid SubjectId { get; set; }
    public Guid? ModuleId { get; set; }
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string FileType { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public int DownloadCount { get; set; }
    public int UpvoteCount { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;
    public virtual Module? Module { get; set; }
    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
