using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class ScoutFilter
{
    public int FilterId { get; set; }

    public int ScoutId { get; set; }

    public string? Sport { get; set; }

    public string? Position { get; set; }

    public int? MinAge { get; set; }

    public int? MaxAge { get; set; }

    public string? Region { get; set; }

    public virtual Scout Scout { get; set; } = null!;
}
