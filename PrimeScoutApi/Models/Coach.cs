using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class Coach
{
    public int CoachId { get; set; }

    public int? UserId { get; set; }

    public string? Name { get; set; }

    public string? Affiliation { get; set; }

    public string? ProfilePhoto { get; set; }

    public string? About { get; set; }

    public virtual ICollection<Match> MatchCreatedByCoaches { get; set; } = new List<Match>();

    public virtual ICollection<Match> MatchVerifiedByCoaches { get; set; } = new List<Match>();

    public virtual ICollection<Medium> Media { get; set; } = new List<Medium>();

    public virtual Team? Team { get; set; }

    public virtual User? User { get; set; }
}
