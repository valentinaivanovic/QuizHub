using KvizWebServer.Models.QuizSolution.SolutionDetails;
using KvizWebServer.Models.QuizSolution.UserAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class SingleChoiceQuestionSolutionDetailsConfiguration : IEntityTypeConfiguration<SingleChoiceQuestionSolutionDetails>
    {
        public void Configure(EntityTypeBuilder<SingleChoiceQuestionSolutionDetails> builder)
        {
            builder.HasKey(x => x.QuestionSolutionDetailsID);
            builder.Property(x => x.QuestionSolutionDetailsID)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.QuestionSolutionInformation)
                   .WithOne()
                   .HasForeignKey<SingleChoiceQuestionSolutionDetails>(x => x.QuestionSolutionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.SingleChoiceQuestionUserAnswer)
                   .WithOne(x => x.SingleChoiceQuestionSolutionDetails)
                   .HasForeignKey<SingleChoiceQuestionUserAnswer>(f => f.SingleChoiceQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
