using KvizWebServer.Models.Quizzes.Answer;
using KvizWebServer.Models.Quizzes.Details;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class FillInQuestionDetailsConfiguration : IEntityTypeConfiguration<FillInQuestionDetails>
    {
        public void Configure(EntityTypeBuilder<FillInQuestionDetails> builder)
        {
            builder.HasKey(x => x.QuestionDetailsID);
            builder.Property(x => x.QuestionDetailsID)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.QuestionInformation)
                   .WithOne()
                   .HasForeignKey<FillInQuestionDetails>(x => x.QuestionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.CorrectAnswer)
                   .WithOne(x => x.FillInQuestionDetails)
                   .HasForeignKey<FillInQuestionAnswer>(f => f.FillInQuestionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
