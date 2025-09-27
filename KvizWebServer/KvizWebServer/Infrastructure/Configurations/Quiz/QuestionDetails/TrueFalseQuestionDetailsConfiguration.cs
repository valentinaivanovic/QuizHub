using KvizWebServer.Models.Quizzes.Answer;
using KvizWebServer.Models.Quizzes.Details;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class TrueFalseQuestionDetailsConfiguration : IEntityTypeConfiguration<TrueFalseQuestionDetails>
    {
        public void Configure(EntityTypeBuilder<TrueFalseQuestionDetails> builder)
        {
            {
                builder.HasKey(x => x.QuestionDetailsID);
                builder.Property(x => x.QuestionDetailsID)
                       .ValueGeneratedOnAdd();

                builder.HasOne(x => x.QuestionInformation)
                       .WithOne()
                       .HasForeignKey<TrueFalseQuestionDetails>(x => x.QuestionInformationID)
                       .IsRequired()
                       .OnDelete(DeleteBehavior.Cascade);

                builder.HasOne(x => x.CorrectAnswer)
                       .WithOne(x => x.TrueFalseQuestionDetails)
                       .HasForeignKey<TrueFalseQuestionAnswer>(f => f.TrueFalseQuestionDetailsID)
                       .IsRequired()
                       .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
}
