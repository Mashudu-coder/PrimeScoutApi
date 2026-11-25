using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class RecruitmentOffer
{
    public int OfferId { get; set; }

    public int ScoutId { get; set; }

    public int AthleteId { get; set; }

    public string? OfferMessage { get; set; }

    public string Status { get; set; } = null!;

    public bool RequiresParentConsent { get; set; }

    public bool? ParentApproved { get; set; }

    public DateTime DateSent { get; set; }

    public DateTime? DateResponded { get; set; }

    public string? Title { get; set; }

    public DateOnly? EventDate { get; set; }

    public string? Location { get; set; }

    public string? AttachmentUrl { get; set; }

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Scout Scout { get; set; } = null!;
}
