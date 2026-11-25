using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class PlayerStatistic
{
    public int StatId { get; set; }

    public int? AthleteId { get; set; }

    public int? MatchId { get; set; }

    public int? Goals { get; set; }

    public int? Assists { get; set; }

    public int? MinutesPlayed { get; set; }

    public decimal? MatchRating { get; set; }

    public int? Cards { get; set; }

    public bool Verified { get; set; }

    public bool Rejected { get; set; }

    public virtual Athlete? Athlete { get; set; }

    public virtual Match? Match { get; set; }
}
