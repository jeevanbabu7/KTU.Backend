using KTUPlatform.Domain.Common;
using KTUPlatform.Domain.Enums;

namespace KTUPlatform.Domain.Entities;

public class User : AuditableEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AppwriteUserId { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Student;

    // Navigation properties
    public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public virtual ICollection<StudyGroupMember> StudyGroupMemberships { get; set; } = new List<StudyGroupMember>();
    public virtual ICollection<StudyGroup> CreatedStudyGroups { get; set; } = new List<StudyGroup>();
    public virtual ICollection<QuestionPaper> QuestionPapers { get; set; } = new List<QuestionPaper>();
    public virtual ICollection<ModuleChat> ModuleChats { get; set; } = new List<ModuleChat>();
    public virtual ICollection<GroupChat> GroupChats { get; set; } = new List<GroupChat>();
}
