using KvizWebServer.Models.QuizSolution;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class QuestionSolutionInformationConfiguration : IEntityTypeConfiguration<QuestionSolutionInformation>
    {
        public void Configure(EntityTypeBuilder<QuestionSolutionInformation> builder)
        {
            builder.HasKey(x => x.QuestionSolutionInformationID);
            builder.Property(x => x.QuestionSolutionInformationID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.QuestionSolutionType)
                   .IsRequired();

            builder.HasOne(q => q.QuestionInformation)
                   .WithMany()
                   .HasForeignKey(q => q.QuestionInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(q => q.QuizSolutionAttemptInformation)
                   .WithMany()
                   .HasForeignKey(q => q.QuizSolutionAttemptInformationID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}