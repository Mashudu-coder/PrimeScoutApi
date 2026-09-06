using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class Match
{
    public int MatchId { get; set; }

    public int? LeagueId { get; set; }

    public DateOnly? MatchDate { get; set; }

    public string? MatchLocation { get; set; }

    public bool? VerifiedStatus { get; set; }

    public int? VerifiedByCoachId { get; set; }

    public string? OpponentTeam { get; set; }

    public string? MatchType { get; set; }

    public int? CreatedByCoachId { get; set; }

    public int? YourScore { get; set; }

    public int? OpponentScore { get; set; }

    public string? Result { get; set; }

    public string? MatchNotes { get; set; }

    public int? HomeTeamId { get; set; }

    public int? AwayTeamId { get; set; }

    public int? HomeScore { get; set; }

    public int? AwayScore { get; set; }

    public string FixtureStatus { get; set; } = null!;

    public virtual Team? AwayTeam { get; set; }

    public virtual Coach? CreatedByCoach { get; set; }

    public virtual Team? HomeTeam { get; set; }

    public virtual League? League { get; set; }

    public virtual ICollection<PlayerMatch> PlayerMatches { get; set; } = new List<PlayerMatch>();

    public virtual ICollection<PlayerStatistic> PlayerStatistics { get; set; } = new List<PlayerStatistic>();

    public virtual Coach? VerifiedByCoach { get; set; }
}
