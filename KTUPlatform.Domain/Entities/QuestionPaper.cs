using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class QuestionPaper : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public Guid SubjectId { get; set; }
    public int Year { get; set; }
    public int Semester { get; set; }
    public string ExamType { get; set; } = string.Empty; // e.g., "Regular", "Supplementary", "Model"
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string FileType { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public int DownloadCount { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;
}
