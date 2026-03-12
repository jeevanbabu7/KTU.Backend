using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class StudyGroupConfiguration : IEntityTypeConfiguration<StudyGroup>
{
    public void Configure(EntityTypeBuilder<StudyGroup> builder)
    {
        builder.ToTable("StudyGroups");

        builder.HasKey(sg => sg.Id);

        builder.Property(sg => sg.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(sg => sg.Description)
            .HasMaxLength(1000);

        builder.HasQueryFilter(sg => !sg.IsDeleted);

        builder.HasOne(sg => sg.Subject)
            .WithMany(s => s.StudyGroups)
            .HasForeignKey(sg => sg.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sg => sg.Creator)
            .WithMany(u => u.CreatedStudyGroups)
            .HasForeignKey(sg => sg.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(sg => sg.Members)
            .WithOne(m => m.StudyGroup)
            .HasForeignKey(m => m.StudyGroupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
