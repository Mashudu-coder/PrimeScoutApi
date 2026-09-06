using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class TeamLeague
{
    public int TeamLeagueId { get; set; }

    public int TeamId { get; set; }

    public int LeagueId { get; set; }

    public DateTime DateJoined { get; set; }

    public virtual League League { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;
}
