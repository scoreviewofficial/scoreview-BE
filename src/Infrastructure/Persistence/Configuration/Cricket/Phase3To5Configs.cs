using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LiveMatchScoreEntity = FSH.WebApi.Domain.Cricket.LiveMatchScore.LiveMatchScore;
using MatchCommentaryEntity = FSH.WebApi.Domain.Cricket.MatchCommentary.MatchCommentary;
using MatchTossEntity = FSH.WebApi.Domain.Cricket.MatchToss.MatchToss;
using PlayerAwardEntity = FSH.WebApi.Domain.Cricket.PlayerAwards.PlayerAward;
using PlayerMatchStatsEntity = FSH.WebApi.Domain.Cricket.PlayerMatchStatistics.PlayerMatchStatistics;
using TeamMatchStatsEntity = FSH.WebApi.Domain.Cricket.TeamMatchStatistics.TeamMatchStatistics;
using TournamentPointsConfigEntity = FSH.WebApi.Domain.Cricket.TournamentPointsConfig.TournamentPointsConfig;
using TournamentPointsTableEntity = FSH.WebApi.Domain.Cricket.TournamentPointsTable.TournamentPointsTable;
using TournamentQualificationEntity = FSH.WebApi.Domain.Cricket.TournamentQualification.TournamentQualification;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket;

public class MatchTossConfig : IEntityTypeConfiguration<MatchTossEntity>
{
    public void Configure(EntityTypeBuilder<MatchTossEntity> builder)
    {
        builder.ToTable("MatchToss");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TossDecision).HasMaxLength(20).IsRequired();
        builder.Property(x => x.TossCall).HasMaxLength(20);
        builder.Property(x => x.TossNotes).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Match>().WithMany().HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.MatchId);
    }
}

public class MatchCommentaryConfig : IEntityTypeConfiguration<MatchCommentaryEntity>
{
    public void Configure(EntityTypeBuilder<MatchCommentaryEntity> builder)
    {
        builder.ToTable("MatchCommentaries");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CommentaryText).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.EventType).HasMaxLength(50).HasDefaultValue("General");
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Match>().WithMany().HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.MatchId, x.InningsNumber, x.OverNumber, x.BallNumber });
    }
}

public class LiveMatchScoreConfig : IEntityTypeConfiguration<LiveMatchScoreEntity>
{
    public void Configure(EntityTypeBuilder<LiveMatchScoreEntity> builder)
    {
        builder.ToTable("LiveMatchScores");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TotalOvers).HasPrecision(5, 1);
        builder.Property(x => x.CurrentRunRate).HasPrecision(6, 2);
        builder.Property(x => x.RequiredRunRate).HasPrecision(6, 2);
        builder.Property(x => x.LastBallSummary).HasMaxLength(200);
        builder.Property(x => x.RecentBallsJson).HasMaxLength(1000);
        builder.Property(x => x.MatchStatus).HasMaxLength(50).HasDefaultValue("Scheduled");
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Match>().WithMany().HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.MatchId);
    }
}

public class PlayerMatchStatisticsConfig : IEntityTypeConfiguration<PlayerMatchStatsEntity>
{
    public void Configure(EntityTypeBuilder<PlayerMatchStatsEntity> builder)
    {
        builder.ToTable("PlayerMatchStatistics");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.StrikeRate).HasPrecision(7, 2);
        builder.Property(x => x.OversBowled).HasPrecision(5, 1);
        builder.Property(x => x.EconomyRate).HasPrecision(6, 2);
        builder.Property(x => x.DismissalType).HasMaxLength(100);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Match>().WithMany().HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Player>().WithMany().HasForeignKey(x => x.PlayerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.MatchId, x.PlayerId });
        builder.HasIndex(x => new { x.MatchId, x.PlayerId, x.Deleted });
        builder.HasIndex(x => new { x.TournamentId, x.PlayerId });
    }
}

public class TeamMatchStatisticsConfig : IEntityTypeConfiguration<TeamMatchStatsEntity>
{
    public void Configure(EntityTypeBuilder<TeamMatchStatsEntity> builder)
    {
        builder.ToTable("TeamMatchStatistics");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TotalOvers).HasPrecision(5, 1);
        builder.Property(x => x.RunRate).HasPrecision(6, 2);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Match>().WithMany().HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.MatchId, x.InningsNumber });
    }
}

public class TournamentPointsConfigConfig : IEntityTypeConfiguration<TournamentPointsConfigEntity>
{
    public void Configure(EntityTypeBuilder<TournamentPointsConfigEntity> builder)
    {
        builder.ToTable("TournamentPointsConfigs");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PointsForWin).HasPrecision(6, 2);
        builder.Property(x => x.PointsForLoss).HasPrecision(6, 2);
        builder.Property(x => x.PointsForTie).HasPrecision(6, 2);
        builder.Property(x => x.PointsForNoResult).HasPrecision(6, 2);
        builder.Property(x => x.PointsForAbandoned).HasPrecision(6, 2);
        builder.Property(x => x.BonusPoints).HasPrecision(6, 2);
        builder.Property(x => x.TieBreakerOrder).HasMaxLength(200);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.TournamentId);
    }
}

public class TournamentPointsTableConfig : IEntityTypeConfiguration<TournamentPointsTableEntity>
{
    public void Configure(EntityTypeBuilder<TournamentPointsTableEntity> builder)
    {
        builder.ToTable("TournamentPointsTable");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Points).HasPrecision(8, 2);
        builder.Property(x => x.OversFaced).HasPrecision(8, 2);
        builder.Property(x => x.OversBowled).HasPrecision(8, 2);
        builder.Property(x => x.NetRunRate).HasPrecision(8, 3);
        builder.Property(x => x.FormGuide).HasMaxLength(50);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.TournamentGroupId, x.Rank });
    }
}

public class TournamentQualificationConfig : IEntityTypeConfiguration<TournamentQualificationEntity>
{
    public void Configure(EntityTypeBuilder<TournamentQualificationEntity> builder)
    {
        builder.ToTable("TournamentQualifications");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.QualificationStatus).HasMaxLength(50).HasDefaultValue("Qualified");
        builder.Property(x => x.Remarks).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.TeamId });
    }
}

public class PlayerAwardConfig : IEntityTypeConfiguration<PlayerAwardEntity>
{
    public void Configure(EntityTypeBuilder<PlayerAwardEntity> builder)
    {
        builder.ToTable("PlayerAwards");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AwardType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.AwardTitle).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Player>().WithMany().HasForeignKey(x => x.PlayerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.MatchId, x.PlayerId });
    }
}
