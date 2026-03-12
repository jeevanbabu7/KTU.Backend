using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class QuestionPaperConfiguration : IEntityTypeConfiguration<QuestionPaper>
{
    public void Configure(EntityTypeBuilder<QuestionPaper> builder)
    {
        builder.ToTable("QuestionPapers");

        builder.HasKey(qp => qp.Id);

        builder.Property(qp => qp.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(qp => qp.ExamType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(qp => qp.FileId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(qp => qp.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(qp => qp.FileUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(qp => qp.FileType)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasQueryFilter(qp => !qp.IsDeleted);

        builder.HasOne(qp => qp.User)
            .WithMany(u => u.QuestionPapers)
            .HasForeignKey(qp => qp.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(qp => qp.Subject)
            .WithMany(s => s.QuestionPapers)
            .HasForeignKey(qp => qp.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(qp => new { qp.SubjectId, qp.Year, qp.Semester });
    }
}
