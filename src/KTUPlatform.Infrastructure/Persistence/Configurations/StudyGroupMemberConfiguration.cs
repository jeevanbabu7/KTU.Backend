using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class StudyGroupMemberConfiguration : IEntityTypeConfiguration<StudyGroupMember>
{
    public void Configure(EntityTypeBuilder<StudyGroupMember> builder)
    {
        builder.ToTable("StudyGroupMembers");

        builder.HasKey(m => m.Id);

        builder.HasQueryFilter(m => !m.IsDeleted);

        builder.HasOne(m => m.StudyGroup)
            .WithMany(sg => sg.Members)
            .HasForeignKey(m => m.StudyGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.User)
            .WithMany(u => u.StudyGroupMemberships)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ensure a user can only be a member once per study group
        builder.HasIndex(m => new { m.StudyGroupId, m.UserId })
            .IsUnique();
    }
}
