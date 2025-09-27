using KvizWebServer.Models.QuizSolution.SolutionDetails;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class MultipleChoiceQuestionSolutionDetailsConfiguration : IEntityTypeConfiguration<MultipleChoiceQuestionSolutionDetails>
    {
        public void Configure(EntityTypeBuilder<MultipleChoiceQuestionSolutionDetails> builder)
        {
            builder.HasKey(x => x.QuestionSolutionDetailsID);
            builder.Property(x => x.QuestionSolutionDetailsID)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.QuestionSolutionInformation)
                   .WithOne()
                   .HasForeignKey<MultipleChoiceQuestionSolutionDetails>(x => x.QuestionSolutionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.UserAnswers)
                   .WithOne(x => x.MultipleChoiceQuestionSolutionDetails)
                   .HasForeignKey(x => x.MultipleChoiceQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}