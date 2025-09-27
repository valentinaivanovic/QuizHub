using KvizWebServer.Models.Quizzes.Answer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class SingleChoiceAnswerConfiguration : IEntityTypeConfiguration<SingleChoiceQuestionAnswer>
    {
        public void Configure(EntityTypeBuilder<SingleChoiceQuestionAnswer> builder)
        {
            builder.HasKey(x => x.AnswerID);
            builder.Property(x => x.AnswerID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.AnswerText)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.IsCorrect)
                   .IsRequired();

            builder.HasOne(x => x.SingleChoiceQuestionDetails)
                   .WithMany(x => x.Answers)
                   .HasForeignKey(x => x.SingleChoiceQuestionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}