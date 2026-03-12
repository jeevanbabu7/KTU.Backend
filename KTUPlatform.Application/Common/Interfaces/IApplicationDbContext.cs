using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Note> Notes { get; }
    DbSet<User> Users { get; }
    DbSet<Subject> Subjects { get; }
    DbSet<Module> Modules { get; }
    DbSet<QuestionPaper> QuestionPapers { get; }
    DbSet<StudyGroup> StudyGroups { get; }
    DbSet<StudyGroupMember> StudyGroupMembers { get; }
    DbSet<Question> Questions { get; }
    DbSet<Answer> Answers { get; }
    DbSet<Vote> Votes { get; }
    DbSet<Comment> Comments { get; }
    DbSet<Tag> Tags { get; }
    DbSet<QuestionTag> QuestionTags { get; }
    DbSet<ModuleChat> ModuleChats { get; }
    DbSet<GroupChat> GroupChats { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
