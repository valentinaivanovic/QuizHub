using KvizWebServer.Models.Quizzes.Answer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations.Quiz
{
    public class FillInQuestionAnswerConfiguration : IEntityTypeConfiguration<FillInQuestionAnswer>
    {
        public void Configure(EntityTypeBuilder<FillInQuestionAnswer> builder)
        {
            builder.HasKey(x => x.AnswerID);
            builder.Property(x => x.AnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.AnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.IsCorrect)
                   .IsRequired();

            builder.HasOne(x => x.FillInQuestionDetails)
                   .WithOne(x => x.CorrectAnswer)
                   .HasForeignKey<FillInQuestionAnswer>(x => x.FillInQuestionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
