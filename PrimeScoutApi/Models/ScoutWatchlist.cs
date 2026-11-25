using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class ScoutWatchlist
{
    public int ScoutWatchlistId { get; set; }

    public int ScoutId { get; set; }

    public int AthleteId { get; set; }

    public string? Tag { get; set; }

    public DateTime DateAdded { get; set; }

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Scout Scout { get; set; } = null!;
}
