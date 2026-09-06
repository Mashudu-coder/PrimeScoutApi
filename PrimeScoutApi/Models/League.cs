using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class League
{
    public int LeagueId { get; set; }

    public string? Name { get; set; }

    public string? Region { get; set; }

    public string? Season { get; set; }

    public int? LeagueAdminId { get; set; }

    public DateOnly? StartDate { get; set; }

    public string? Venue { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual LeagueAdmin? LeagueAdmin { get; set; }

    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();

    public virtual ICollection<TeamLeague> TeamLeagues { get; set; } = new List<TeamLeague>();
}
