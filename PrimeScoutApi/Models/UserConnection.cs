using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class UserConnection
{
    public int ConnectionId { get; set; }

    public int FollowerUserId { get; set; }

    public int FollowingUserId { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual User FollowerUser { get; set; } = null!;

    public virtual User FollowingUser { get; set; } = null!;
}
