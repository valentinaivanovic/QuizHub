using KvizWebServer.Models.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KvizWebServer.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Username);

            builder.HasIndex(x => x.Email).IsUnique();

            builder.Property(x => x.Password)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Image).
                HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Username)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasMany(u => u.QuizSolutionAttempts)
                   .WithOne(q => q.User)
                   .HasForeignKey(q => q.Username)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}