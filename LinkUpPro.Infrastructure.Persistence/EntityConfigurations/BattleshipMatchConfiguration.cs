using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class BattleshipMatchConfiguration : IEntityTypeConfiguration<BattleshipMatch>
    {
        public void Configure(EntityTypeBuilder<BattleshipMatch> builder)
        {
            builder.ToTable("BattleshipMatches");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.State)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(m => m.WinnerReason)
                .HasConversion<int>();

            builder.Property(m => m.CreatedAt)
                .IsRequired();

            // Relacion con Player1
            builder.HasOne(m => m.Player1)
                .WithMany()
                .HasForeignKey(m => m.Player1Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion con Player2
            builder.HasOne(m => m.Player2)
                .WithMany()
                .HasForeignKey(m => m.Player2Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion con Winner
            builder.HasOne(m => m.Winner)
                .WithMany()
                .HasForeignKey(m => m.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
