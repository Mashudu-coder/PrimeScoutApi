using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class ScoutView
{
    public int ScoutViewId { get; set; }

    public int ScoutId { get; set; }

    public int AthleteId { get; set; }

    public DateTime ViewedDate { get; set; }

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Scout Scout { get; set; } = null!;
}
