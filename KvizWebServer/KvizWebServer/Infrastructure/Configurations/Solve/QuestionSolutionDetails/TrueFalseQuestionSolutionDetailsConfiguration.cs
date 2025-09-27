using KvizWebServer.Models.QuizSolution.SolutionDetails;
using KvizWebServer.Models.QuizSolution.UserAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class TrueFalseQuestionSolutionDetailsConfiguration : IEntityTypeConfiguration<TrueFalseQuestionSolutionDetails>
    {
        public void Configure(EntityTypeBuilder<TrueFalseQuestionSolutionDetails> builder)
        {
            builder.HasKey(x => x.QuestionSolutionDetailsID);
            builder.Property(x => x.QuestionSolutionDetailsID)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.QuestionSolutionInformation)
                   .WithOne()
                   .HasForeignKey<TrueFalseQuestionSolutionDetails>(x => x.QuestionSolutionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.TrueFalseQuestionUserAnswer)
                   .WithOne(x => x.TrueFalseQuestionSolutionDetails)
                   .HasForeignKey<TrueFalseQuestionUserAnswer>(f => f.TrueFalseQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
