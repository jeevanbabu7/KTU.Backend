using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("Notes");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(n => n.Description)
            .HasMaxLength(1000);

        builder.Property(n => n.FileId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(n => n.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(n => n.FileUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(n => n.FileType)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasQueryFilter(n => !n.IsDeleted);

        builder.HasOne(n => n.User)
            .WithMany(u => u.Notes)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.Subject)
            .WithMany(s => s.Notes)
            .HasForeignKey(n => n.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.Module)
            .WithMany(m => m.Notes)
            .HasForeignKey(n => n.ModuleId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
