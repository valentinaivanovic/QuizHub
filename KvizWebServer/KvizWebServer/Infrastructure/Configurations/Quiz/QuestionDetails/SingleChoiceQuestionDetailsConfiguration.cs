using KvizWebServer.Models.Quizzes.Details;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class SingleChoiceQuestionDetailsConfiguration : IEntityTypeConfiguration<SingleChoiceQuestionDetails>
    {
        public void Configure(EntityTypeBuilder<SingleChoiceQuestionDetails> builder)
        {
            builder.HasKey(x => x.QuestionDetailsID);
            builder.Property(x => x.QuestionDetailsID)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.QuestionInformation)
                   .WithOne()
                   .HasForeignKey<SingleChoiceQuestionDetails>(x => x.QuestionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Answers)
                   .WithOne(x => x.SingleChoiceQuestionDetails)
                   .HasForeignKey(x => x.SingleChoiceQuestionDetailsID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
