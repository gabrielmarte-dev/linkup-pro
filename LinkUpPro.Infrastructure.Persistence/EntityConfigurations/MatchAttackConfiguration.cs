using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class MatchAttackConfiguration : IEntityTypeConfiguration<MatchAttack>
    {
        public void Configure(EntityTypeBuilder<MatchAttack> builder)
        {
            builder.ToTable("MatchAttacks");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.TargetRow)
                .IsRequired();

            builder.Property(a => a.TargetCol)
                .IsRequired();

            builder.Property(a => a.IsHit)
                .IsRequired();

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            // Relacion con Match
            builder.HasOne(a => a.Match)
                .WithMany(m => m.Attacks)
                .HasForeignKey(a => a.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacion con Attacker
            builder.HasOne(a => a.Attacker)
                .WithMany()
                .HasForeignKey(a => a.AttackerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
