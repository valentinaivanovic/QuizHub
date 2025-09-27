using KvizWebServer.Models.QuizSolution.UserAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations.Solve
{
    public class FillInQuestionUserAnswerConfiguration : IEntityTypeConfiguration<FillInQuestionUserAnswer>
    {
        public void Configure(EntityTypeBuilder<FillInQuestionUserAnswer> builder)
        {
            builder.HasKey(x => x.UserAnswerID);
            builder.Property(x => x.UserAnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.UserAnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasOne(x => x.FillInQuestionSolutionDetails)
                   .WithOne(x => x.FillInQuestionUserAnswer)
                   .HasForeignKey<FillInQuestionUserAnswer>(x => x.FillInQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
