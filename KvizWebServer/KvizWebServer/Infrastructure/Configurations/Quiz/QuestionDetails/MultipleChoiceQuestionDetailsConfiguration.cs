using KvizWebServer.Models.Quizzes.Details;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class MultipleChoiceQuestionDetailsConfiguration : IEntityTypeConfiguration<MultipleChoiceQuestionDetails>
    {
        public void Configure(EntityTypeBuilder<MultipleChoiceQuestionDetails> builder)
        {
            builder.HasKey(x => x.QuestionDetailsID);
            builder.Property(x => x.QuestionDetailsID)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.QuestionInformation)
                   .WithOne()
                   .HasForeignKey<MultipleChoiceQuestionDetails>(x => x.QuestionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Answers)
                   .WithOne(x => x.MultipleChoiceQuestionDetails)
                   .HasForeignKey(x => x.MultipleChoiceQuestionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}