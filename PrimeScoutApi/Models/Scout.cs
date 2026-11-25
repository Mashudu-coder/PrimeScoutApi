using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class Scout
{
    public int ScoutId { get; set; }

    public int? UserId { get; set; }

    public string? Name { get; set; }

    public string? Organization { get; set; }

    public string? SportFocus { get; set; }

    public string? ContactInfo { get; set; }

    public string? ProfilePhoto { get; set; }

    public string? About { get; set; }

    public virtual ICollection<RecruitmentOffer> RecruitmentOffers { get; set; } = new List<RecruitmentOffer>();

    public virtual ICollection<ScoutFavorite> ScoutFavorites { get; set; } = new List<ScoutFavorite>();

    public virtual ICollection<ScoutFilter> ScoutFilters { get; set; } = new List<ScoutFilter>();

    public virtual ICollection<ScoutView> ScoutViews { get; set; } = new List<ScoutView>();

    public virtual ICollection<ScoutWatchlist> ScoutWatchlists { get; set; } = new List<ScoutWatchlist>();

    public virtual User? User { get; set; }
}
