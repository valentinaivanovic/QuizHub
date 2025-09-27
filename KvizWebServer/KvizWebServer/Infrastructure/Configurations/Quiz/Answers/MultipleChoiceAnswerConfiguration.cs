using KvizWebServer.Models.Quizzes.Answer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations.Quiz
{
    public class MultipleChoiceAnswerConfiguration : IEntityTypeConfiguration<MultipleChoiceQuestionAnswer>
    {
        public void Configure(EntityTypeBuilder<MultipleChoiceQuestionAnswer> builder)
        {
            builder.HasKey(x => x.AnswerID);
            builder.Property(x => x.AnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.AnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.IsCorrect)
                   .IsRequired();

            builder.HasOne(x => x.MultipleChoiceQuestionDetails)
                   .WithMany(x => x.Answers)
                   .HasForeignKey(x => x.MultipleChoiceQuestionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}