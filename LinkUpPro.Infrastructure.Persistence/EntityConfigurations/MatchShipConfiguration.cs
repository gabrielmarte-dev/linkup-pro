using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class MatchShipConfiguration : IEntityTypeConfiguration<MatchShip>
    {
        public void Configure(EntityTypeBuilder<MatchShip> builder)
        {
            builder.ToTable("MatchShips");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.ShipType)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(s => s.Direction)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(s => s.OriginRow)
                .IsRequired();

            builder.Property(s => s.OriginCol)
                .IsRequired();

            // Relacion con Match
            builder.HasOne(s => s.Match)
                .WithMany(m => m.Ships)
                .HasForeignKey(s => s.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacion con Player
            builder.HasOne(s => s.Player)
                .WithMany()
                .HasForeignKey(s => s.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
