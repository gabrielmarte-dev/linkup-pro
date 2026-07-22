using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class FriendshipConfiguration : IEntityTypeConfiguration<Friendship>
    {
        public void Configure(EntityTypeBuilder<Friendship> builder)
        {
            builder.ToTable("Friendships");

            // Clave compuesta unica para la pareja de usuarios
            builder.HasKey(f => new { f.UserId1, f.UserId2 });

            builder.Property(f => f.UserId1).HasMaxLength(450);
            builder.Property(f => f.UserId2).HasMaxLength(450);

            builder.Property(f => f.Status)
                .IsRequired()
                .HasConversion<int>(); // Almacenar el Enum como entero

            builder.Property(f => f.CreatedAt)
                .IsRequired();

            // Relacion con el primer usuario de la pareja
            builder.HasOne(f => f.User1)
                .WithMany()
                .HasForeignKey(f => f.UserId1)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion con el segundo usuario de la pareja
            builder.HasOne(f => f.User2)
                .WithMany()
                .HasForeignKey(f => f.UserId2)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
