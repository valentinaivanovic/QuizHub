using KvizWebServer.Models.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class QuestionInformationConfiguration : IEntityTypeConfiguration<QuestionInformation>
    {
        public void Configure(EntityTypeBuilder<QuestionInformation> builder)
        {
            builder.HasKey(x => x.QuestionInformationID);
            builder.Property(x => x.QuestionInformationID)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.Text)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.QuestionDetailsType)
                   .IsRequired();

            builder.HasOne(q => q.Quiz)
                   .WithMany(qz => qz.QuestionInformations)
                   .HasForeignKey(q => q.QuizID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(q => q.QuestionCategory)
                   .WithMany(c => c.QuestionInformations)
                   .HasForeignKey(q => q.QuestionCategoryID)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}