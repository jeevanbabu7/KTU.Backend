using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("Modules");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Description)
            .HasMaxLength(1000);

        builder.HasQueryFilter(m => !m.IsDeleted);

        builder.HasOne(m => m.Subject)
            .WithMany(s => s.Modules)
            .HasForeignKey(m => m.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Notes)
            .WithOne(n => n.Module)
            .HasForeignKey(n => n.ModuleId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
