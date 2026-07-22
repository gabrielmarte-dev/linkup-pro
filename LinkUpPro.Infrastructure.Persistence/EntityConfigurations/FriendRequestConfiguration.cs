using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class FriendRequestConfiguration : IEntityTypeConfiguration<FriendRequest>
    {
        public void Configure(EntityTypeBuilder<FriendRequest> builder)
        {
            builder.ToTable("FriendRequests");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.SenderId).IsRequired().HasMaxLength(450);
            builder.Property(r => r.ReceiverId).IsRequired().HasMaxLength(450);

            builder.Property(r => r.State)
                .IsRequired()
                .HasConversion<int>(); // Almacenar el Enum como entero

            builder.Property(r => r.IsVisibleForSender)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            // Relacion con el emisor
            builder.HasOne(r => r.Sender)
                .WithMany()
                .HasForeignKey(r => r.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion con el receptor
            builder.HasOne(r => r.Receiver)
                .WithMany()
                .HasForeignKey(r => r.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indice unico filtrado para evitar duplicados pendientes (State = 1, es decir, Pending)
            builder.HasIndex(r => new { r.SenderId, r.ReceiverId })
                .IsUnique()
                .HasFilter("[State] = 1");
        }
    }
}
