using KvizWebServer.Models.Quizzes.Answer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations.Quiz
{
    public class TrueFalseAnswerConfiguration : IEntityTypeConfiguration<TrueFalseQuestionAnswer>
    {
        public void Configure(EntityTypeBuilder<TrueFalseQuestionAnswer> builder)
        {
            builder.HasKey(x => x.AnswerID);
            builder.Property(x => x.AnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.AnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.IsCorrect)
                   .IsRequired();

            builder.HasOne(a => a.TrueFalseQuestionDetails)
                   .WithOne(q => q.CorrectAnswer)
                   .HasForeignKey<TrueFalseQuestionAnswer>(a => a.TrueFalseQuestionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
