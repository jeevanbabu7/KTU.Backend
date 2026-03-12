using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class GroupChatConfiguration : IEntityTypeConfiguration<GroupChat>
{
    public void Configure(EntityTypeBuilder<GroupChat> builder)
    {
        builder.ToTable("GroupChats");

        builder.HasKey(gc => gc.Id);

        builder.Property(gc => gc.Message)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(gc => gc.CreatedAt)
            .IsRequired();

        builder.HasQueryFilter(gc => !gc.IsDeleted);

        // Relationships
        builder.HasOne(gc => gc.StudyGroup)
            .WithMany(sg => sg.GroupChats)
            .HasForeignKey(gc => gc.StudyGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(gc => gc.User)
            .WithMany(u => u.GroupChats)
            .HasForeignKey(gc => gc.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(gc => gc.StudyGroupId);
        builder.HasIndex(gc => gc.UserId);
        builder.HasIndex(gc => gc.CreatedAt);
    }
}
