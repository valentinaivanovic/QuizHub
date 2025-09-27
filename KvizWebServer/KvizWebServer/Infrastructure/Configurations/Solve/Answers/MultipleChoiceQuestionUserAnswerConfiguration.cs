using KvizWebServer.Models.QuizSolution.UserAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations.Solve
{
    public class MultipleChoiceQuestionUserAnswerConfiguration : IEntityTypeConfiguration<MultipleChoiceQuestionUserAnswer>
    {
        public void Configure(EntityTypeBuilder<MultipleChoiceQuestionUserAnswer> builder)
        {
            builder.HasKey(x => x.UserAnswerID);
            builder.Property(x => x.UserAnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.UserAnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasOne(x => x.MultipleChoiceQuestionSolutionDetails)
                   .WithMany(x => x.UserAnswers)
                   .HasForeignKey(x => x.MultipleChoiceQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
