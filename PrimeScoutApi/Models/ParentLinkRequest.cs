using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class ParentLinkRequest
{
    public int RequestId { get; set; }

    public int AthleteId { get; set; }

    public int ParentId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime DateRequested { get; set; }

    public DateTime? DateResponded { get; set; }

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Parent Parent { get; set; } = null!;
}
