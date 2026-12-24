
using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.BallByBall;
using FSH.WebApi.Domain.Cricket.Matches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.BallByBall;

public class BallByBallConfig : IEntityTypeConfiguration<BallByBallEntity>
{
    public void Configure(EntityTypeBuilder<BallByBallEntity> builder)
    {
        builder.ToTable("BallByBall");

        builder.IsMultiTenant();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InningsNumber)
            .IsRequired();

        builder.Property(x => x.OverNumber)
            .IsRequired();

        builder.Property(x => x.BallNumber)
            .IsRequired();

        builder.Property(x => x.RunsScored)
            .IsRequired();

        builder.Property(x => x.ExtraRuns)
            .IsRequired();

        builder.Property(x => x.ExtraType)
            .HasMaxLength(50);

        builder.Property(x => x.WicketType)
            .HasMaxLength(100);

        builder.Property(x => x.IsWicket)
            .HasDefaultValue(false);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasOne<Match>()
            .WithMany()
            .HasForeignKey(x => x.MatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.MatchId,
            x.InningsNumber,
            x.OverNumber,
            x.BallNumber
        });

        builder.HasIndex(x => new { x.MatchId, x.InningsNumber, x.Deleted });
    }
}
