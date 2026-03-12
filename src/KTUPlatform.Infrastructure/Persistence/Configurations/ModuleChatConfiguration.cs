using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class ModuleChatConfiguration : IEntityTypeConfiguration<ModuleChat>
{
    public void Configure(EntityTypeBuilder<ModuleChat> builder)
    {
        builder.ToTable("ModuleChats");

        builder.HasKey(mc => mc.Id);

        builder.Property(mc => mc.Message)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(mc => mc.CreatedAt)
            .IsRequired();

        builder.HasQueryFilter(mc => !mc.IsDeleted);

        // Relationships
        builder.HasOne(mc => mc.Module)
            .WithMany(m => m.ModuleChats)
            .HasForeignKey(mc => mc.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mc => mc.User)
            .WithMany(u => u.ModuleChats)
            .HasForeignKey(mc => mc.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(mc => mc.ModuleId);
        builder.HasIndex(mc => mc.UserId);
        builder.HasIndex(mc => mc.CreatedAt);
    }
}
