using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Rankings;
using FSH.WebApi.Domain.Cricket.Teams;
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;
using LiveMatchScoreEntity = FSH.WebApi.Domain.Cricket.LiveMatchScore.LiveMatchScore;
using MatchCommentaryEntity = FSH.WebApi.Domain.Cricket.MatchCommentary.MatchCommentary;
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;
using MatchTossEntity = FSH.WebApi.Domain.Cricket.MatchToss.MatchToss;
using PlayerMatchStatsEntity = FSH.WebApi.Domain.Cricket.PlayerMatchStatistics.PlayerMatchStatistics;
using TeamMatchStatsEntity = FSH.WebApi.Domain.Cricket.TeamMatchStatistics.TeamMatchStatistics;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Application.Cricket.LiveScoring;

public class BallsByMatchSpec : Specification<BallByBallEntity>
{
    public BallsByMatchSpec(Guid matchId)
    {
        Query
            .AsNoTracking()
            .Where(b => !b.Deleted && b.MatchId == matchId)
            .OrderBy(b => b.InningsNumber)
            .ThenBy(b => b.OverNumber)
            .ThenBy(b => b.BallNumber)
            .ThenBy(b => b.CreatedOn);
    }
}

public class InningsByMatchSpec : Specification<MatchInningsEntity>
{
    public InningsByMatchSpec(Guid matchId)
    {
        Query
            .Where(i => !i.Deleted && i.MatchId == matchId)
            .OrderBy(i => i.InningsNumber);
    }
}

public class TeamStatsByMatchSpec : Specification<TeamMatchStatsEntity>
{
    public TeamStatsByMatchSpec(Guid matchId)
    {
        Query.Where(t => !t.Deleted && t.MatchId == matchId);
    }
}

public class PlayerStatsByMatchSpec : Specification<PlayerMatchStatsEntity>
{
    public PlayerStatsByMatchSpec(Guid matchId)
    {
        Query.Where(p => !p.Deleted && p.MatchId == matchId);
    }
}

public class LiveScoreByMatchSpec : Specification<LiveMatchScoreEntity>, ISingleResultSpecification
{
    public LiveScoreByMatchSpec(Guid matchId)
    {
        Query.Where(l => !l.Deleted && l.MatchId == matchId);
    }
}

public class TossByMatchSpec : Specification<MatchTossEntity>, ISingleResultSpecification
{
    public TossByMatchSpec(Guid matchId)
    {
        Query
            .AsNoTracking()
            .Where(t => !t.Deleted && t.MatchId == matchId);
    }
}

public class ResultByMatchSpec : Specification<MatchResultEntity>, ISingleResultSpecification
{
    public ResultByMatchSpec(Guid matchId)
    {
        Query
            .AsNoTracking()
            .Where(r => !r.Deleted && r.MatchId == matchId);
    }
}

public class RulesByTournamentSpec : Specification<TournamentRulesEntity>, ISingleResultSpecification
{
    public RulesByTournamentSpec(Guid tournamentId)
    {
        Query
            .AsNoTracking()
            .Where(r => !r.Deleted && r.TournamentId == tournamentId);
    }
}

public class LatestCommentaryByMatchSpec : Specification<MatchCommentaryEntity>
{
    public LatestCommentaryByMatchSpec(Guid matchId, int take = 6)
    {
        Query
            .AsNoTracking()
            .Where(c => !c.Deleted && c.MatchId == matchId)
            .OrderByDescending(c => c.InningsNumber)
            .ThenByDescending(c => c.OverNumber)
            .ThenByDescending(c => c.BallNumber)
            .Take(take);
    }
}

public class PlayersByIdsSpec : Specification<Player>
{
    public PlayersByIdsSpec(IEnumerable<Guid> ids)
    {
        var idList = ids.Distinct().ToList();
        Query
            .AsNoTracking()
            .Where(p => !p.Deleted && idList.Contains(p.Id));
    }
}

public class TeamsByIdsSpec : Specification<Team>
{
    public TeamsByIdsSpec(IEnumerable<Guid> ids)
    {
        var idList = ids.Distinct().ToList();
        Query
            .AsNoTracking()
            .Where(t => !t.Deleted && idList.Contains(t.Id));
    }
}

public class RankingPointsByMatchSpec : Specification<PlayerMatchRankingPoint>
{
    public RankingPointsByMatchSpec(Guid matchId)
    {
        Query.Where(p => !p.Deleted && p.MatchId == matchId);
    }
}
