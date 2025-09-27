using KvizWebServer.Models.QuizSolution.SolutionDetails;
using KvizWebServer.Models.QuizSolution.UserAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class FillInQuestionSolutionDetailsConfiguration : IEntityTypeConfiguration<FillInQuestionSolutionDetails>
    {
        public void Configure(EntityTypeBuilder<FillInQuestionSolutionDetails> builder)
        {
            builder.HasKey(x => x.QuestionSolutionDetailsID);
            builder.Property(x => x.QuestionSolutionDetailsID)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.QuestionSolutionInformation)
                   .WithOne()
                   .HasForeignKey<FillInQuestionSolutionDetails>(x => x.QuestionSolutionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.FillInQuestionUserAnswer)
                   .WithOne(x => x.FillInQuestionSolutionDetails)
                   .HasForeignKey<FillInQuestionUserAnswer>(f => f.FillInQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
