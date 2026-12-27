using System.Collections.ObjectModel;

namespace FSH.WebApi.Shared.Authorization;

public static class FSHAction
{
    public const string View = nameof(View);
    public const string Search = nameof(Search);
    public const string Create = nameof(Create);
    public const string Update = nameof(Update);
    public const string Delete = nameof(Delete);
    public const string Export = nameof(Export);
    public const string Generate = nameof(Generate);
    public const string Clean = nameof(Clean);
    public const string UpgradeSubscription = nameof(UpgradeSubscription);
}

public static class FSHResource
{
    public const string Tenants = nameof(Tenants);
    public const string Dashboard = nameof(Dashboard);
    public const string Hangfire = nameof(Hangfire);
    public const string Users = nameof(Users);
    public const string UserRoles = nameof(UserRoles);
    public const string Roles = nameof(Roles);
    public const string RoleClaims = nameof(RoleClaims);
    public const string Products = nameof(Products);
    public const string Brands = nameof(Brands);
    public const string Tournaments = nameof(Tournaments);
    public const string Teams = nameof(Teams);
    public const string TournamentTeams = nameof(TournamentTeams);
    public const string Players = nameof(Players);
    public const string TeamPlayers = nameof(TeamPlayers);
    public const string Matches = nameof(Matches);
    public const string MatchPlayingXI = nameof(MatchPlayingXI);
    public const string BallByBall = nameof(BallByBall);
    public const string MatchInnings = nameof(MatchInnings);
    public const string MatchResult = nameof(MatchResult);
    public const string MatchOfficial = nameof(MatchOfficial);
    public const string TournamentRegistrations = nameof(TournamentRegistrations);
    public const string TeamSlots = nameof(TeamSlots);
    public const string TeamSlotBookings = nameof(TeamSlotBookings);
    public const string TournamentRounds = nameof(TournamentRounds);
    public const string TournamentGroups = nameof(TournamentGroups);
    public const string TournamentGroupTeams = nameof(TournamentGroupTeams);
    public const string TournamentRules = nameof(TournamentRules);
    public const string MatchSchedules = nameof(MatchSchedules);
    public const string MatchFixtures = nameof(MatchFixtures);
    public const string MatchToss = nameof(MatchToss);
    public const string MatchCommentary = nameof(MatchCommentary);
    public const string LiveMatchScore = nameof(LiveMatchScore);
    public const string PlayerMatchStatistics = nameof(PlayerMatchStatistics);
    public const string TeamMatchStatistics = nameof(TeamMatchStatistics);
    public const string TournamentPointsConfig = nameof(TournamentPointsConfig);
    public const string TournamentPointsTable = nameof(TournamentPointsTable);
    public const string TournamentQualification = nameof(TournamentQualification);
    public const string PlayerAwards = nameof(PlayerAwards);
    public const string CricketHistory = nameof(CricketHistory);
    public const string Grounds = nameof(Grounds);
    public const string TournamentCategories = nameof(TournamentCategories);
    public const string BallTypes = nameof(BallTypes);
    public const string PitchTypes = nameof(PitchTypes);
    public const string MatchTypes = nameof(MatchTypes);
    public const string CricketMasters = nameof(CricketMasters);
    public const string RankingPointsConfig = nameof(RankingPointsConfig);
    public const string CricketRankings = nameof(CricketRankings);
}

public static class FSHPermissions
{
    private static readonly FSHPermission[] _all = new FSHPermission[]
    {
        new("View Dashboard", FSHAction.View, FSHResource.Dashboard),
        new("View Hangfire", FSHAction.View, FSHResource.Hangfire),
        new("View Users", FSHAction.View, FSHResource.Users),
        new("Search Users", FSHAction.Search, FSHResource.Users),
        new("Create Users", FSHAction.Create, FSHResource.Users),
        new("Update Users", FSHAction.Update, FSHResource.Users),
        new("Delete Users", FSHAction.Delete, FSHResource.Users),
        new("Export Users", FSHAction.Export, FSHResource.Users),
        new("View UserRoles", FSHAction.View, FSHResource.UserRoles),
        new("Update UserRoles", FSHAction.Update, FSHResource.UserRoles),
        new("View Roles", FSHAction.View, FSHResource.Roles),
        new("Create Roles", FSHAction.Create, FSHResource.Roles),
        new("Update Roles", FSHAction.Update, FSHResource.Roles),
        new("Delete Roles", FSHAction.Delete, FSHResource.Roles),
        new("View RoleClaims", FSHAction.View, FSHResource.RoleClaims),
        new("Update RoleClaims", FSHAction.Update, FSHResource.RoleClaims),
        new("View Products", FSHAction.View, FSHResource.Products, IsBasic: true),
        new("Search Products", FSHAction.Search, FSHResource.Products, IsBasic: true),
        new("Create Products", FSHAction.Create, FSHResource.Products),
        new("Update Products", FSHAction.Update, FSHResource.Products),
        new("Delete Products", FSHAction.Delete, FSHResource.Products),
        new("Export Products", FSHAction.Export, FSHResource.Products),
        new("View Brands", FSHAction.View, FSHResource.Brands, IsBasic: true),
        new("Search Brands", FSHAction.Search, FSHResource.Brands, IsBasic: true),
        new("Create Brands", FSHAction.Create, FSHResource.Brands),
        new("Update Brands", FSHAction.Update, FSHResource.Brands),
        new("Delete Brands", FSHAction.Delete, FSHResource.Brands),
        new("Generate Brands", FSHAction.Generate, FSHResource.Brands),
        new("Clean Brands", FSHAction.Clean, FSHResource.Brands),
        new("View Tenants", FSHAction.View, FSHResource.Tenants, IsRoot: true),
        new("Create Tenants", FSHAction.Create, FSHResource.Tenants, IsRoot: true),
        new("Update Tenants", FSHAction.Update, FSHResource.Tenants, IsRoot: true),
        new("Upgrade Tenant Subscription", FSHAction.UpgradeSubscription, FSHResource.Tenants, IsRoot: true),

        // Tournament Permissions
        new("View Tournaments", FSHAction.View, FSHResource.Tournaments, IsBasic: true),
        new("Search Tournaments", FSHAction.Search, FSHResource.Tournaments, IsBasic: true),
        new("Create Tournaments", FSHAction.Create, FSHResource.Tournaments),
        new("Update Tournaments", FSHAction.Update, FSHResource.Tournaments),
        new("Delete Tournaments", FSHAction.Delete, FSHResource.Tournaments),

        new("View Teams", FSHAction.View, FSHResource.Teams, IsBasic: true),
        new("Search Teams", FSHAction.Search, FSHResource.Teams, IsBasic: true),
        new("Create Teams", FSHAction.Create, FSHResource.Teams),
        new("Update Teams", FSHAction.Update, FSHResource.Teams),
        new("Delete Teams", FSHAction.Delete, FSHResource.Teams),

        new("View Tournament Teams", FSHAction.View, FSHResource.TournamentTeams, IsBasic: true),
        new("Search Tournament Teams", FSHAction.Search, FSHResource.TournamentTeams, IsBasic: true),
        new("Create Tournament Teams", FSHAction.Create, FSHResource.TournamentTeams),
        new("Update Tournament Teams", FSHAction.Update, FSHResource.TournamentTeams),
        new("Delete Tournament Teams", FSHAction.Delete, FSHResource.TournamentTeams),

        new("View Players", FSHAction.View, FSHResource.Players, IsBasic: true),
        new("Search Players", FSHAction.Search, FSHResource.Players, IsBasic: true),
        new("Create Players", FSHAction.Create, FSHResource.Players),
        new("Update Players", FSHAction.Update, FSHResource.Players),
        new("Delete Players", FSHAction.Delete, FSHResource.Players),

        new("View Team Players", FSHAction.View, FSHResource.TeamPlayers, IsBasic: true),
        new("Search Team Players", FSHAction.Search, FSHResource.TeamPlayers, IsBasic: true),
        new("Create Team Players", FSHAction.Create, FSHResource.TeamPlayers),
        new("Update Team Players", FSHAction.Update, FSHResource.TeamPlayers),
        new("Delete Team Players", FSHAction.Delete, FSHResource.TeamPlayers),

        new("View Matches", FSHAction.View, FSHResource.Matches, IsBasic: true),
        new("Search Matches", FSHAction.Search, FSHResource.Matches, IsBasic: true),
        new("Create Matches", FSHAction.Create, FSHResource.Matches),
        new("Update Matches", FSHAction.Update, FSHResource.Matches),
        new("Delete Matches", FSHAction.Delete, FSHResource.Matches),

        new("View Match Playing XI", FSHAction.View, FSHResource.MatchPlayingXI, IsBasic: true),
        new("Search Match Playing XI", FSHAction.Search, FSHResource.MatchPlayingXI, IsBasic: true),
        new("Create Match Playing XI", FSHAction.Create, FSHResource.MatchPlayingXI),
        new("Update Match Playing XI", FSHAction.Update, FSHResource.MatchPlayingXI),
        new("Delete Match Playing XI", FSHAction.Delete, FSHResource.MatchPlayingXI),

        new("View Ball By Ball", FSHAction.View, FSHResource.BallByBall, IsBasic: true),
        new("Search Ball By Ball", FSHAction.Search, FSHResource.BallByBall, IsBasic: true),
        new("Create Ball By Ball", FSHAction.Create, FSHResource.BallByBall),
        new("Update Ball By Ball", FSHAction.Update, FSHResource.BallByBall),
        new("Delete Ball By Ball", FSHAction.Delete, FSHResource.BallByBall),

        new("View Match Innings", FSHAction.View, FSHResource.MatchInnings, IsBasic: true),
        new("Search Match Innings", FSHAction.Search, FSHResource.MatchInnings, IsBasic: true),
        new("Create Match Innings", FSHAction.Create, FSHResource.MatchInnings),
        new("Update Match Innings", FSHAction.Update, FSHResource.MatchInnings),
        new("Delete Match Innings", FSHAction.Delete, FSHResource.MatchInnings),

        new("View Match Result", FSHAction.View, FSHResource.MatchResult, IsBasic: true),
        new("Search Match Result", FSHAction.Search, FSHResource.MatchResult, IsBasic: true),
        new("Create Match Result", FSHAction.Create, FSHResource.MatchResult),
        new("Update Match Result", FSHAction.Update, FSHResource.MatchResult),
        new("Delete Match Result", FSHAction.Delete, FSHResource.MatchResult),

        new("View Match Official", FSHAction.View, FSHResource.MatchOfficial, IsBasic: true),
        new("Search Match Official", FSHAction.Search, FSHResource.MatchOfficial, IsBasic: true),
        new("Create Match Official", FSHAction.Create, FSHResource.MatchOfficial),
        new("Update Match Official", FSHAction.Update, FSHResource.MatchOfficial),
        new("Delete Match Official", FSHAction.Delete, FSHResource.MatchOfficial),

        // Phase 2 - Tournament Operations & Scheduling
        new("View Tournament Registrations", FSHAction.View, FSHResource.TournamentRegistrations, IsBasic: true),
        new("Search Tournament Registrations", FSHAction.Search, FSHResource.TournamentRegistrations, IsBasic: true),
        new("Create Tournament Registrations", FSHAction.Create, FSHResource.TournamentRegistrations, IsBasic: true),
        new("Update Tournament Registrations", FSHAction.Update, FSHResource.TournamentRegistrations),
        new("Delete Tournament Registrations", FSHAction.Delete, FSHResource.TournamentRegistrations),

        new("View Team Slots", FSHAction.View, FSHResource.TeamSlots, IsBasic: true),
        new("Search Team Slots", FSHAction.Search, FSHResource.TeamSlots, IsBasic: true),
        new("Create Team Slots", FSHAction.Create, FSHResource.TeamSlots),
        new("Update Team Slots", FSHAction.Update, FSHResource.TeamSlots),
        new("Delete Team Slots", FSHAction.Delete, FSHResource.TeamSlots),

        new("View Team Slot Bookings", FSHAction.View, FSHResource.TeamSlotBookings, IsBasic: true),
        new("Search Team Slot Bookings", FSHAction.Search, FSHResource.TeamSlotBookings, IsBasic: true),
        new("Create Team Slot Bookings", FSHAction.Create, FSHResource.TeamSlotBookings, IsBasic: true),
        new("Update Team Slot Bookings", FSHAction.Update, FSHResource.TeamSlotBookings),
        new("Delete Team Slot Bookings", FSHAction.Delete, FSHResource.TeamSlotBookings),

        new("View Tournament Rounds", FSHAction.View, FSHResource.TournamentRounds, IsBasic: true),
        new("Search Tournament Rounds", FSHAction.Search, FSHResource.TournamentRounds, IsBasic: true),
        new("Create Tournament Rounds", FSHAction.Create, FSHResource.TournamentRounds),
        new("Update Tournament Rounds", FSHAction.Update, FSHResource.TournamentRounds),
        new("Delete Tournament Rounds", FSHAction.Delete, FSHResource.TournamentRounds),

        new("View Tournament Groups", FSHAction.View, FSHResource.TournamentGroups, IsBasic: true),
        new("Search Tournament Groups", FSHAction.Search, FSHResource.TournamentGroups, IsBasic: true),
        new("Create Tournament Groups", FSHAction.Create, FSHResource.TournamentGroups),
        new("Update Tournament Groups", FSHAction.Update, FSHResource.TournamentGroups),
        new("Delete Tournament Groups", FSHAction.Delete, FSHResource.TournamentGroups),

        new("View Tournament Group Teams", FSHAction.View, FSHResource.TournamentGroupTeams, IsBasic: true),
        new("Search Tournament Group Teams", FSHAction.Search, FSHResource.TournamentGroupTeams, IsBasic: true),
        new("Create Tournament Group Teams", FSHAction.Create, FSHResource.TournamentGroupTeams),
        new("Update Tournament Group Teams", FSHAction.Update, FSHResource.TournamentGroupTeams),
        new("Delete Tournament Group Teams", FSHAction.Delete, FSHResource.TournamentGroupTeams),

        new("View Tournament Rules", FSHAction.View, FSHResource.TournamentRules, IsBasic: true),
        new("Search Tournament Rules", FSHAction.Search, FSHResource.TournamentRules, IsBasic: true),
        new("Create Tournament Rules", FSHAction.Create, FSHResource.TournamentRules),
        new("Update Tournament Rules", FSHAction.Update, FSHResource.TournamentRules),
        new("Delete Tournament Rules", FSHAction.Delete, FSHResource.TournamentRules),

        new("View Match Schedules", FSHAction.View, FSHResource.MatchSchedules, IsBasic: true),
        new("Search Match Schedules", FSHAction.Search, FSHResource.MatchSchedules, IsBasic: true),
        new("Create Match Schedules", FSHAction.Create, FSHResource.MatchSchedules),
        new("Update Match Schedules", FSHAction.Update, FSHResource.MatchSchedules),
        new("Delete Match Schedules", FSHAction.Delete, FSHResource.MatchSchedules),

        new("View Match Fixtures", FSHAction.View, FSHResource.MatchFixtures, IsBasic: true),
        new("Search Match Fixtures", FSHAction.Search, FSHResource.MatchFixtures, IsBasic: true),
        new("Create Match Fixtures", FSHAction.Create, FSHResource.MatchFixtures),
        new("Update Match Fixtures", FSHAction.Update, FSHResource.MatchFixtures),
        new("Delete Match Fixtures", FSHAction.Delete, FSHResource.MatchFixtures),
        new("Generate Match Fixtures", FSHAction.Generate, FSHResource.MatchFixtures),

        // Phase 3 - Match Operations
        new("View Match Toss", FSHAction.View, FSHResource.MatchToss, IsBasic: true),
        new("Search Match Toss", FSHAction.Search, FSHResource.MatchToss, IsBasic: true),
        new("Create Match Toss", FSHAction.Create, FSHResource.MatchToss),
        new("Update Match Toss", FSHAction.Update, FSHResource.MatchToss),
        new("Delete Match Toss", FSHAction.Delete, FSHResource.MatchToss),

        new("View Match Commentary", FSHAction.View, FSHResource.MatchCommentary, IsBasic: true),
        new("Search Match Commentary", FSHAction.Search, FSHResource.MatchCommentary, IsBasic: true),
        new("Create Match Commentary", FSHAction.Create, FSHResource.MatchCommentary),
        new("Update Match Commentary", FSHAction.Update, FSHResource.MatchCommentary),
        new("Delete Match Commentary", FSHAction.Delete, FSHResource.MatchCommentary),

        // Phase 4 - Live Scoring & Statistics
        new("View Live Match Score", FSHAction.View, FSHResource.LiveMatchScore, IsBasic: true),
        new("Search Live Match Score", FSHAction.Search, FSHResource.LiveMatchScore, IsBasic: true),
        new("Create Live Match Score", FSHAction.Create, FSHResource.LiveMatchScore),
        new("Update Live Match Score", FSHAction.Update, FSHResource.LiveMatchScore),
        new("Delete Live Match Score", FSHAction.Delete, FSHResource.LiveMatchScore),

        new("View Player Match Statistics", FSHAction.View, FSHResource.PlayerMatchStatistics, IsBasic: true),
        new("Search Player Match Statistics", FSHAction.Search, FSHResource.PlayerMatchStatistics, IsBasic: true),
        new("Create Player Match Statistics", FSHAction.Create, FSHResource.PlayerMatchStatistics),
        new("Update Player Match Statistics", FSHAction.Update, FSHResource.PlayerMatchStatistics),
        new("Delete Player Match Statistics", FSHAction.Delete, FSHResource.PlayerMatchStatistics),

        new("View Team Match Statistics", FSHAction.View, FSHResource.TeamMatchStatistics, IsBasic: true),
        new("Search Team Match Statistics", FSHAction.Search, FSHResource.TeamMatchStatistics, IsBasic: true),
        new("Create Team Match Statistics", FSHAction.Create, FSHResource.TeamMatchStatistics),
        new("Update Team Match Statistics", FSHAction.Update, FSHResource.TeamMatchStatistics),
        new("Delete Team Match Statistics", FSHAction.Delete, FSHResource.TeamMatchStatistics),

        // Phase 5 - Points, Standings, Qualification, Awards & History
        new("View Tournament Points Config", FSHAction.View, FSHResource.TournamentPointsConfig, IsBasic: true),
        new("Search Tournament Points Config", FSHAction.Search, FSHResource.TournamentPointsConfig, IsBasic: true),
        new("Create Tournament Points Config", FSHAction.Create, FSHResource.TournamentPointsConfig),
        new("Update Tournament Points Config", FSHAction.Update, FSHResource.TournamentPointsConfig),
        new("Delete Tournament Points Config", FSHAction.Delete, FSHResource.TournamentPointsConfig),

        new("View Tournament Points Table", FSHAction.View, FSHResource.TournamentPointsTable, IsBasic: true),
        new("Search Tournament Points Table", FSHAction.Search, FSHResource.TournamentPointsTable, IsBasic: true),
        new("Create Tournament Points Table", FSHAction.Create, FSHResource.TournamentPointsTable),
        new("Update Tournament Points Table", FSHAction.Update, FSHResource.TournamentPointsTable),
        new("Delete Tournament Points Table", FSHAction.Delete, FSHResource.TournamentPointsTable),
        new("Generate Tournament Points Table", FSHAction.Generate, FSHResource.TournamentPointsTable),

        new("View Tournament Qualification", FSHAction.View, FSHResource.TournamentQualification, IsBasic: true),
        new("Search Tournament Qualification", FSHAction.Search, FSHResource.TournamentQualification, IsBasic: true),
        new("Create Tournament Qualification", FSHAction.Create, FSHResource.TournamentQualification),
        new("Update Tournament Qualification", FSHAction.Update, FSHResource.TournamentQualification),
        new("Delete Tournament Qualification", FSHAction.Delete, FSHResource.TournamentQualification),
        new("Generate Tournament Qualification", FSHAction.Generate, FSHResource.TournamentQualification),

        new("View Player Awards", FSHAction.View, FSHResource.PlayerAwards, IsBasic: true),
        new("Search Player Awards", FSHAction.Search, FSHResource.PlayerAwards, IsBasic: true),
        new("Create Player Awards", FSHAction.Create, FSHResource.PlayerAwards),
        new("Update Player Awards", FSHAction.Update, FSHResource.PlayerAwards),
        new("Delete Player Awards", FSHAction.Delete, FSHResource.PlayerAwards),

        new("View Cricket History", FSHAction.View, FSHResource.CricketHistory, IsBasic: true),
        new("Search Cricket History", FSHAction.Search, FSHResource.CricketHistory, IsBasic: true),

        // Cricket Masters
        new("View Grounds", FSHAction.View, FSHResource.Grounds, IsBasic: true),
        new("Search Grounds", FSHAction.Search, FSHResource.Grounds, IsBasic: true),
        new("Create Grounds", FSHAction.Create, FSHResource.Grounds),
        new("Update Grounds", FSHAction.Update, FSHResource.Grounds),
        new("Delete Grounds", FSHAction.Delete, FSHResource.Grounds),

        new("View Tournament Categories", FSHAction.View, FSHResource.TournamentCategories, IsBasic: true),
        new("Search Tournament Categories", FSHAction.Search, FSHResource.TournamentCategories, IsBasic: true),
        new("Create Tournament Categories", FSHAction.Create, FSHResource.TournamentCategories),
        new("Update Tournament Categories", FSHAction.Update, FSHResource.TournamentCategories),
        new("Delete Tournament Categories", FSHAction.Delete, FSHResource.TournamentCategories),

        new("View Ball Types", FSHAction.View, FSHResource.BallTypes, IsBasic: true),
        new("Search Ball Types", FSHAction.Search, FSHResource.BallTypes, IsBasic: true),
        new("Create Ball Types", FSHAction.Create, FSHResource.BallTypes),
        new("Update Ball Types", FSHAction.Update, FSHResource.BallTypes),
        new("Delete Ball Types", FSHAction.Delete, FSHResource.BallTypes),

        new("View Pitch Types", FSHAction.View, FSHResource.PitchTypes, IsBasic: true),
        new("Search Pitch Types", FSHAction.Search, FSHResource.PitchTypes, IsBasic: true),
        new("Create Pitch Types", FSHAction.Create, FSHResource.PitchTypes),
        new("Update Pitch Types", FSHAction.Update, FSHResource.PitchTypes),
        new("Delete Pitch Types", FSHAction.Delete, FSHResource.PitchTypes),

        new("View Match Types", FSHAction.View, FSHResource.MatchTypes, IsBasic: true),
        new("Search Match Types", FSHAction.Search, FSHResource.MatchTypes, IsBasic: true),
        new("Create Match Types", FSHAction.Create, FSHResource.MatchTypes),
        new("Update Match Types", FSHAction.Update, FSHResource.MatchTypes),
        new("Delete Match Types", FSHAction.Delete, FSHResource.MatchTypes),

        new("View Cricket Masters", FSHAction.View, FSHResource.CricketMasters, IsBasic: true),
        new("Search Cricket Masters", FSHAction.Search, FSHResource.CricketMasters, IsBasic: true),
        new("Create Cricket Masters", FSHAction.Create, FSHResource.CricketMasters),
        new("Update Cricket Masters", FSHAction.Update, FSHResource.CricketMasters),
        new("Delete Cricket Masters", FSHAction.Delete, FSHResource.CricketMasters),

        // Ranking System
        new("View Ranking Points Config", FSHAction.View, FSHResource.RankingPointsConfig, IsBasic: true),
        new("Create Ranking Points Config", FSHAction.Create, FSHResource.RankingPointsConfig),
        new("Update Ranking Points Config", FSHAction.Update, FSHResource.RankingPointsConfig),
        new("Delete Ranking Points Config", FSHAction.Delete, FSHResource.RankingPointsConfig),

        new("View Cricket Rankings", FSHAction.View, FSHResource.CricketRankings, IsBasic: true),
        new("Search Cricket Rankings", FSHAction.Search, FSHResource.CricketRankings, IsBasic: true),
        new("Generate Cricket Rankings", FSHAction.Generate, FSHResource.CricketRankings),

    };

    public static IReadOnlyList<FSHPermission> All { get; } = new ReadOnlyCollection<FSHPermission>(_all);
    public static IReadOnlyList<FSHPermission> Root { get; } = new ReadOnlyCollection<FSHPermission>(_all.Where(p => p.IsRoot).ToArray());
    public static IReadOnlyList<FSHPermission> Admin { get; } = new ReadOnlyCollection<FSHPermission>(_all.Where(p => !p.IsRoot).ToArray());
    public static IReadOnlyList<FSHPermission> Basic { get; } = new ReadOnlyCollection<FSHPermission>(_all.Where(p => p.IsBasic).ToArray());
}

public record FSHPermission(string Description, string Action, string Resource, bool IsBasic = false, bool IsRoot = false)
{
    public string Name => NameFor(Action, Resource);
    public static string NameFor(string action, string resource) => $"Permissions.{resource}.{action}";
}
