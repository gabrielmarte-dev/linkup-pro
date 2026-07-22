using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.ToTable("Posts");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Content)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(p => p.ContentType)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(p => p.ImagePath)
                .HasMaxLength(500);

            builder.Property(p => p.YouTubeVideoId)
                .HasMaxLength(100);

            builder.Property(p => p.Privacy)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(p => p.AllowComments)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(p => p.CreatedAt)
                .IsRequired();

            // Relacion con el usuario creador
            builder.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
