using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class QuiizConfiguration : IEntityTypeConfiguration<KvizWebServer.Models.Quizzes.Quiz>
    {
        public void Configure(EntityTypeBuilder<KvizWebServer.Models.Quizzes.Quiz> builder)
        {
            builder.HasKey(x => x.QuizID);
            builder.Property(x => x.QuizID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.Title)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.Description)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.DifficultyLevel)
                   .IsRequired();

            builder.Property(x => x.TimeLimit)
                   .IsRequired();

            builder.Property(x => x.Available)
                   .IsRequired();

            builder.HasMany(q => q.QuestionInformations)
                    .WithOne(q => q.Quiz)
                    .HasForeignKey(q => q.QuizID)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(q => q.QuizSolutionAttempts)
                   .WithOne(q => q.Quiz)
                   .HasForeignKey(q => q.QuizId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}