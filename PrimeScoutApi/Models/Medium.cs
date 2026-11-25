using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class Medium
{
    public int MediaId { get; set; }

    public int? AthleteId { get; set; }

    public string? FileType { get; set; }

    public int? FileSize { get; set; }

    public DateTime? UploadDate { get; set; }

    public string? FileUrl { get; set; }

    public bool? Verified { get; set; }

    public int? VerifiedByCoachId { get; set; }

    public string? Caption { get; set; }

    public bool Rejected { get; set; }

    public virtual Athlete? Athlete { get; set; }

    public virtual ICollection<MediaComment> MediaComments { get; set; } = new List<MediaComment>();

    public virtual ICollection<MediaLike> MediaLikes { get; set; } = new List<MediaLike>();

    public virtual Coach? VerifiedByCoach { get; set; }
}
