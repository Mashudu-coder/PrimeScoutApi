using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class MediaComment
{
    public int MediaCommentId { get; set; }

    public int MediaId { get; set; }

    public int AthleteId { get; set; }

    public string CommentText { get; set; } = null!;

    public DateTime CommentDate { get; set; }

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Medium Media { get; set; } = null!;
}
