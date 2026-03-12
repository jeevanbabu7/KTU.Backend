using KTUPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KTUPlatform.Infrastructure.Persistence.Configurations;

public class VoteConfiguration : IEntityTypeConfiguration<Vote>
{
    public void Configure(EntityTypeBuilder<Vote> builder)
    {
        builder.ToTable("Votes");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Type)
            .IsRequired();

        builder.HasQueryFilter(v => !v.IsDeleted);

        builder.HasOne(v => v.User)
            .WithMany(u => u.Votes)
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Question)
            .WithMany(q => q.Votes)
            .HasForeignKey(v => v.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(v => v.Answer)
            .WithMany(a => a.Votes)
            .HasForeignKey(v => v.AnswerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Ensure a user can only vote once per question or answer
        builder.HasIndex(v => new { v.UserId, v.QuestionId })
            .IsUnique()
            .HasFilter("\"QuestionId\" IS NOT NULL");

        builder.HasIndex(v => new { v.UserId, v.AnswerId })
            .IsUnique()
            .HasFilter("\"AnswerId\" IS NOT NULL");
    }
}
