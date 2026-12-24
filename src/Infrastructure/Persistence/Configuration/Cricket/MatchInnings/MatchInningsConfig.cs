
using Finbuckle.MultiTenant.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchInnings;

public class MatchInningsConfig : IEntityTypeConfiguration<MatchInningsEntity>
{
    public void Configure(EntityTypeBuilder<MatchInningsEntity> builder)
    {
        builder.ToTable("MatchInnings");

        builder.IsMultiTenant();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MatchId).IsRequired();
        builder.Property(x => x.InningsNumber).IsRequired();
        builder.Property(x => x.BattingTeamId).IsRequired();
        builder.Property(x => x.BowlingTeamId).IsRequired();
        builder.Property(x => x.TotalRuns).IsRequired();
        builder.Property(x => x.TotalWickets).IsRequired();

        builder.Property(x => x.TotalOvers)
            .HasPrecision(5, 1)
            .IsRequired();

        builder.Property(x => x.IsCompleted).IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.Property(x => x.Deleted)
            .HasDefaultValue(false);

        builder.HasOne<FSH.WebApi.Domain.Cricket.Matches.Match>()
            .WithMany()
            .HasForeignKey(x => x.MatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.MatchId, x.InningsNumber });
        builder.HasIndex(x => new { x.MatchId, x.InningsNumber, x.Deleted });
    }
}
