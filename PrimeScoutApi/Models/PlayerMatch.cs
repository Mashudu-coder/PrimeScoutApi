using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class PlayerMatch
{
    public int PlayerMatchId { get; set; }

    public int? AthleteId { get; set; }

    public int? MatchId { get; set; }

    public virtual Athlete? Athlete { get; set; }

    public virtual Match? Match { get; set; }
}
