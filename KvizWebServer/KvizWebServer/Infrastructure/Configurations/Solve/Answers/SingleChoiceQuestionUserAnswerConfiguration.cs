using KvizWebServer.Models.QuizSolution.UserAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations.Solve
{
    public class SingleChoiceQuestionUserAnswerConfiguration : IEntityTypeConfiguration<SingleChoiceQuestionUserAnswer>
    {
        public void Configure(EntityTypeBuilder<SingleChoiceQuestionUserAnswer> builder)
        {
            builder.HasKey(x => x.UserAnswerID);
            builder.Property(x => x.UserAnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.UserAnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasOne(x => x.SingleChoiceQuestionSolutionDetails)
                   .WithOne(x => x.SingleChoiceQuestionUserAnswer)
                   .HasForeignKey<SingleChoiceQuestionUserAnswer>(x => x.SingleChoiceQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
