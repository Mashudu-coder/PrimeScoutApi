using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class Team
{
    public int TeamId { get; set; }

    public int CoachId { get; set; }

    public string? TeamName { get; set; }

    public string InviteCode { get; set; } = null!;

    public virtual ICollection<Athlete> Athletes { get; set; } = new List<Athlete>();

    public virtual Coach Coach { get; set; } = null!;

    public virtual ICollection<Match> MatchAwayTeams { get; set; } = new List<Match>();

    public virtual ICollection<Match> MatchHomeTeams { get; set; } = new List<Match>();

    public virtual ICollection<TeamLeague> TeamLeagues { get; set; } = new List<TeamLeague>();
}
