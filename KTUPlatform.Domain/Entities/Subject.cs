using KTUPlatform.Domain.Common;

namespace KTUPlatform.Domain.Entities;

public class Subject : AuditableEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Branch { get; set; }
    public int? Credits { get; set; }
    public int? Semester { get; set; }

    // Navigation properties
    public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
    public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual ICollection<QuestionPaper> QuestionPapers { get; set; } = new List<QuestionPaper>();
    public virtual ICollection<StudyGroup> StudyGroups { get; set; } = new List<StudyGroup>();
}
