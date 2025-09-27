using KvizWebServer.Models.QuizSolution;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class QuizSolutionAttemptConfiguration : IEntityTypeConfiguration<QuizSolutionAttempt>
    {
        public void Configure(EntityTypeBuilder<QuizSolutionAttempt> builder)
        {
            builder.HasKey(x => x.QuizSolutionAttemptID);
            builder.Property(x => x.QuizSolutionAttemptID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.NumberOfCorrectAnswers)
                   .IsRequired();

            builder.Property(x => x.NumberOfAllAnswers)
                   .IsRequired();

            builder.Property(x => x.NumberOfBadAnswers)
                   .IsRequired();

            builder.Property(x => x.ScorePoints)
                    .IsRequired();

            builder.Property(x => x.ScorePercentage)
                   .IsRequired();

            builder.Property(x => x.AttemptDate)
                   .IsRequired();

            builder.Property(x => x.Duration)
                   .IsRequired();

            builder.HasOne(q => q.Quiz)
                   .WithMany(qz => qz.QuizSolutionAttempts)
                   .HasForeignKey(q => q.QuizId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(q => q.User)
                   .WithMany(c => c.QuizSolutionAttempts)
                   .HasForeignKey(q => q.Username)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(q => q.QuestionSolutionInformations)
                   .WithOne(q => q.QuizSolutionAttemptInformation)
                   .HasForeignKey(q => q.QuizSolutionAttemptInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
