using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class Athlete
{
    public int AthleteId { get; set; }

    public int? UserId { get; set; }

    public string? Name { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Sport { get; set; }

    public string? Position { get; set; }

    public string? CareerProgression { get; set; }

    public string? ProfilePhoto { get; set; }

    public bool? Verified { get; set; }

    public int? ParentId { get; set; }

    public int? TeamId { get; set; }

    public string? Region { get; set; }

    public string? About { get; set; }

    public int? JerseyNumber { get; set; }

    public bool AccountLocked { get; set; }

    public bool Recommended { get; set; }

    public string? DominantSide { get; set; }

    public virtual ICollection<Medium> Media { get; set; } = new List<Medium>();

    public virtual ICollection<MediaComment> MediaComments { get; set; } = new List<MediaComment>();

    public virtual ICollection<MediaLike> MediaLikes { get; set; } = new List<MediaLike>();

    public virtual Parent? Parent { get; set; }

    public virtual ICollection<ParentLinkRequest> ParentLinkRequests { get; set; } = new List<ParentLinkRequest>();

    public virtual ICollection<PlayerMatch> PlayerMatches { get; set; } = new List<PlayerMatch>();

    public virtual ICollection<PlayerStatistic> PlayerStatistics { get; set; } = new List<PlayerStatistic>();

    public virtual ICollection<RecruitmentOffer> RecruitmentOffers { get; set; } = new List<RecruitmentOffer>();

    public virtual ICollection<ScoutFavorite> ScoutFavorites { get; set; } = new List<ScoutFavorite>();

    public virtual ICollection<ScoutView> ScoutViews { get; set; } = new List<ScoutView>();

    public virtual ICollection<ScoutWatchlist> ScoutWatchlists { get; set; } = new List<ScoutWatchlist>();

    public virtual Team? Team { get; set; }

    public virtual User? User { get; set; }
}
