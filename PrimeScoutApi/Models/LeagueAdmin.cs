using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class LeagueAdmin
{
    public int LeagueAdminId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string? Organization { get; set; }

    public virtual ICollection<League> Leagues { get; set; } = new List<League>();

    public virtual User User { get; set; } = null!;
}
