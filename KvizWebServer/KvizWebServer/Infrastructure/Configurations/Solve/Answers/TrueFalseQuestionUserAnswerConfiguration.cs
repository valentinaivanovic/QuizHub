using KvizWebServer.Models.QuizSolution.UserAnswers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations.Solve
{
    public class TrueFalseQuestionUserAnswerConfiguration : IEntityTypeConfiguration<TrueFalseQuestionUserAnswer>
    {
        public void Configure(EntityTypeBuilder<TrueFalseQuestionUserAnswer> builder)
        {
            builder.HasKey(x => x.UserAnswerID);
            builder.Property(x => x.UserAnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.UserAnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasOne(x => x.TrueFalseQuestionSolutionDetails)
                   .WithOne(x => x.TrueFalseQuestionUserAnswer)
                   .HasForeignKey<TrueFalseQuestionUserAnswer>(x => x.TrueFalseQuestionSolutionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
