using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications");

            builder.HasKey(n => n.Id);

            builder.Property(n => n.RecipientId).IsRequired().HasMaxLength(450);
            builder.Property(n => n.ActorId).IsRequired().HasMaxLength(450);

            builder.Property(n => n.ActivityType)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(n => n.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(n => n.IsRead)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(n => n.CreatedAt)
                .IsRequired();

            // Relaciones con los usuarios
            builder.HasOne(n => n.Recipient)
                .WithMany()
                .HasForeignKey(n => n.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Actor)
                .WithMany()
                .HasForeignKey(n => n.ActorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion con el post relacionado
            builder.HasOne(n => n.RelatedPost)
                .WithMany()
                .HasForeignKey(n => n.RelatedPostId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
