using System;
using System.Collections.Generic;

namespace PrimeScoutAPIs.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Role { get; set; }

    public string? Status { get; set; }

    public DateTime? LastLogin { get; set; }

    public virtual Athlete? Athlete { get; set; }

    public virtual Coach? Coach { get; set; }

    public virtual ICollection<LeagueAdmin> LeagueAdmins { get; set; } = new List<LeagueAdmin>();

    public virtual ICollection<Message> MessageReceivers { get; set; } = new List<Message>();

    public virtual ICollection<Message> MessageSenders { get; set; } = new List<Message>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual Parent? Parent { get; set; }

    public virtual Scout? Scout { get; set; }

    public virtual ICollection<UserConnection> UserConnectionFollowerUsers { get; set; } = new List<UserConnection>();

    public virtual ICollection<UserConnection> UserConnectionFollowingUsers { get; set; } = new List<UserConnection>();
}
