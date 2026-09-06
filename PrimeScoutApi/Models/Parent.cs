using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class Parent
{
    public int ParentId { get; set; }

    public int? UserId { get; set; }

    public string? Name { get; set; }

    public string? ContactInfo { get; set; }

    public bool? ConsentStatus { get; set; }

    public virtual ICollection<Athlete> Athletes { get; set; } = new List<Athlete>();

    public virtual ICollection<ParentLinkRequest> ParentLinkRequests { get; set; } = new List<ParentLinkRequest>();

    public virtual User? User { get; set; }
}
