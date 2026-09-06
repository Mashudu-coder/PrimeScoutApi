using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class MediaLike
{
    public int MediaLikeId { get; set; }

    public int MediaId { get; set; }

    public int AthleteId { get; set; }

    public DateTime LikedDate { get; set; }

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Medium Media { get; set; } = null!;
}
