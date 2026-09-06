using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class ScoutFavorite
{
    public int ScoutFavoriteId { get; set; }

    public int ScoutId { get; set; }

    public int AthleteId { get; set; }

    public DateTime FavoritedDate { get; set; }

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Scout Scout { get; set; } = null!;
}
