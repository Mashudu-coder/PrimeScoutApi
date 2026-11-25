using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PrimeScoutAPIs.Models;

namespace PrimeScoutAPIs.Data;

public partial class PrimeScoutContext : DbContext
{
    public PrimeScoutContext()
    {
    }

    public PrimeScoutContext(DbContextOptions<PrimeScoutContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Athlete> Athletes { get; set; }

    public virtual DbSet<Coach> Coaches { get; set; }

    public virtual DbSet<League> Leagues { get; set; }

    public virtual DbSet<LeagueAdmin> LeagueAdmins { get; set; }

    public virtual DbSet<Match> Matches { get; set; }

    public virtual DbSet<MediaComment> MediaComments { get; set; }

    public virtual DbSet<MediaLike> MediaLikes { get; set; }

    public virtual DbSet<Medium> Media { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Parent> Parents { get; set; }

    public virtual DbSet<ParentLinkRequest> ParentLinkRequests { get; set; }

    public virtual DbSet<PlayerMatch> PlayerMatches { get; set; }

    public virtual DbSet<PlayerStatistic> PlayerStatistics { get; set; }

    public virtual DbSet<RecruitmentOffer> RecruitmentOffers { get; set; }

    public virtual DbSet<Scout> Scouts { get; set; }

    public virtual DbSet<ScoutFavorite> ScoutFavorites { get; set; }

    public virtual DbSet<ScoutFilter> ScoutFilters { get; set; }

    public virtual DbSet<ScoutView> ScoutViews { get; set; }

    public virtual DbSet<ScoutWatchlist> ScoutWatchlists { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<TeamLeague> TeamLeagues { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserConnection> UserConnections { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=SOIT-SQL.MANDELA.AC.ZA;Database=GRP-03-28;User Id=GRP-03-28;Password=grp-03-28-2026#;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Athlete>(entity =>
        {
            entity.HasKey(e => e.AthleteId).HasName("PK__Athlete__56D7B31809F99E35");

            entity.ToTable("Athlete");

            entity.HasIndex(e => e.TeamId, "IX_Athlete_TeamID");

            entity.HasIndex(e => e.UserId, "UQ__Athlete__1788CCAD199FFE40").IsUnique();

            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.CareerProgression).HasColumnType("text");
            entity.Property(e => e.DominantSide).HasMaxLength(10);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProfilePhoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Region)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sport)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TeamId).HasColumnName("TeamID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Verified).HasDefaultValue(false);

            entity.HasOne(d => d.Parent).WithMany(p => p.Athletes)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK__Athlete__ParentI__4222D4EF");

            entity.HasOne(d => d.Team).WithMany(p => p.Athletes)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("FK_Athlete_Team");

            entity.HasOne(d => d.User).WithOne(p => p.Athlete)
                .HasForeignKey<Athlete>(d => d.UserId)
                .HasConstraintName("FK__Athlete__UserID__412EB0B6");
        });

        modelBuilder.Entity<Coach>(entity =>
        {
            entity.HasKey(e => e.CoachId).HasName("PK__Coach__F411D9A12F50D3AD");

            entity.ToTable("Coach");

            entity.HasIndex(e => e.UserId, "UQ__Coach__1788CCAD8545140F").IsUnique();

            entity.Property(e => e.CoachId).HasColumnName("CoachID");
            entity.Property(e => e.About)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Affiliation)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProfilePhoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.Coach)
                .HasForeignKey<Coach>(d => d.UserId)
                .HasConstraintName("FK__Coach__UserID__45F365D3");
        });

        modelBuilder.Entity<League>(entity =>
        {
            entity.HasKey(e => e.LeagueId).HasName("PK__League__10ABBC146DDD4C8B");

            entity.ToTable("League");

            entity.Property(e => e.LeagueId).HasColumnName("LeagueID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LeagueAdminId).HasColumnName("LeagueAdminID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Region)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Season)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Venue).HasMaxLength(200);

            entity.HasOne(d => d.LeagueAdmin).WithMany(p => p.Leagues)
                .HasForeignKey(d => d.LeagueAdminId)
                .HasConstraintName("FK_League_LeagueAdmin");
        });

        modelBuilder.Entity<LeagueAdmin>(entity =>
        {
            entity.ToTable("LeagueAdmin");

            entity.Property(e => e.LeagueAdminId).HasColumnName("LeagueAdminID");
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Organization).HasMaxLength(200);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.LeagueAdmins)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_LeagueAdmin_User");
        });

        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.MatchId).HasName("PK__Match__4218C837CB014333");

            entity.ToTable("Match");

            entity.HasIndex(e => e.CreatedByCoachId, "IX_Match_CreatedByCoachID");

            entity.Property(e => e.MatchId).HasColumnName("MatchID");
            entity.Property(e => e.CreatedByCoachId).HasColumnName("CreatedByCoachID");
            entity.Property(e => e.FixtureStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");
            entity.Property(e => e.LeagueId).HasColumnName("LeagueID");
            entity.Property(e => e.MatchLocation)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MatchNotes)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.MatchType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.OpponentTeam)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Result)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.VerifiedByCoachId).HasColumnName("VerifiedByCoachID");
            entity.Property(e => e.VerifiedStatus).HasDefaultValue(false);

            entity.HasOne(d => d.AwayTeam).WithMany(p => p.MatchAwayTeams)
                .HasForeignKey(d => d.AwayTeamId)
                .HasConstraintName("FK_Match_AwayTeam");

            entity.HasOne(d => d.CreatedByCoach).WithMany(p => p.MatchCreatedByCoaches)
                .HasForeignKey(d => d.CreatedByCoachId)
                .HasConstraintName("FK_Match_CreatedByCoach");

            entity.HasOne(d => d.HomeTeam).WithMany(p => p.MatchHomeTeams)
                .HasForeignKey(d => d.HomeTeamId)
                .HasConstraintName("FK_Match_HomeTeam");

            entity.HasOne(d => d.League).WithMany(p => p.Matches)
                .HasForeignKey(d => d.LeagueId)
                .HasConstraintName("FK__Match__LeagueID__4BAC3F29");

            entity.HasOne(d => d.VerifiedByCoach).WithMany(p => p.MatchVerifiedByCoaches)
                .HasForeignKey(d => d.VerifiedByCoachId)
                .HasConstraintName("FK__Match__VerifiedB__4CA06362");
        });

        modelBuilder.Entity<MediaComment>(entity =>
        {
            entity.ToTable("MediaComment");

            entity.HasIndex(e => e.AthleteId, "IX_MediaComment_AthleteID");

            entity.HasIndex(e => e.MediaId, "IX_MediaComment_MediaID");

            entity.Property(e => e.MediaCommentId).HasColumnName("MediaCommentID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.CommentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CommentText)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MediaId).HasColumnName("MediaID");

            entity.HasOne(d => d.Athlete).WithMany(p => p.MediaComments)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK_MediaComment_Athlete");

            entity.HasOne(d => d.Media).WithMany(p => p.MediaComments)
                .HasForeignKey(d => d.MediaId)
                .HasConstraintName("FK_MediaComment_Media");
        });

        modelBuilder.Entity<MediaLike>(entity =>
        {
            entity.ToTable("MediaLike");

            entity.HasIndex(e => e.AthleteId, "IX_MediaLike_AthleteID");

            entity.HasIndex(e => e.MediaId, "IX_MediaLike_MediaID");

            entity.HasIndex(e => new { e.MediaId, e.AthleteId }, "UQ_MediaLike").IsUnique();

            entity.Property(e => e.MediaLikeId).HasColumnName("MediaLikeID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.LikedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MediaId).HasColumnName("MediaID");

            entity.HasOne(d => d.Athlete).WithMany(p => p.MediaLikes)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK_MediaLike_Athlete");

            entity.HasOne(d => d.Media).WithMany(p => p.MediaLikes)
                .HasForeignKey(d => d.MediaId)
                .HasConstraintName("FK_MediaLike_Media");
        });

        modelBuilder.Entity<Medium>(entity =>
        {
            entity.HasKey(e => e.MediaId).HasName("PK__Media__B2C2B5AF8829F810");

            entity.Property(e => e.MediaId).HasColumnName("MediaID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.Caption)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.FileType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FileUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("FileURL");
            entity.Property(e => e.UploadDate).HasColumnType("datetime");
            entity.Property(e => e.Verified).HasDefaultValue(false);
            entity.Property(e => e.VerifiedByCoachId).HasColumnName("VerifiedByCoachID");

            entity.HasOne(d => d.Athlete).WithMany(p => p.Media)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK__Media__AthleteID__5812160E");

            entity.HasOne(d => d.VerifiedByCoach).WithMany(p => p.Media)
                .HasForeignKey(d => d.VerifiedByCoachId)
                .HasConstraintName("FK__Media__VerifiedB__59063A47");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C037C027E9693");

            entity.Property(e => e.MessageId).HasColumnName("MessageID");
            entity.Property(e => e.DateSent)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MessageText).HasColumnType("text");
            entity.Property(e => e.ReceiverId).HasColumnName("ReceiverID");
            entity.Property(e => e.SenderId).HasColumnName("SenderID");

            entity.HasOne(d => d.Receiver).WithMany(p => p.MessageReceivers)
                .HasForeignKey(d => d.ReceiverId)
                .HasConstraintName("FK__Messages__Receiv__5DCAEF64");

            entity.HasOne(d => d.Sender).WithMany(p => p.MessageSenders)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK__Messages__Sender__5CD6CB2B");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E32E07A47EC");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Notificat__UserI__619B8048");
        });

        modelBuilder.Entity<Parent>(entity =>
        {
            entity.HasKey(e => e.ParentId).HasName("PK__Parent__D339510F97D7C4D3");

            entity.ToTable("Parent");

            entity.HasIndex(e => e.UserId, "UQ__Parent__1788CCADD3816D0C").IsUnique();

            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.ContactInfo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.Parent)
                .HasForeignKey<Parent>(d => d.UserId)
                .HasConstraintName("FK__Parent__UserID__3C69FB99");
        });

        modelBuilder.Entity<ParentLinkRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId);

            entity.ToTable("ParentLinkRequest");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.DateRequested)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DateResponded).HasColumnType("datetime");
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Athlete).WithMany(p => p.ParentLinkRequests)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK_ParentLinkRequest_Athlete");

            entity.HasOne(d => d.Parent).WithMany(p => p.ParentLinkRequests)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ParentLinkRequest_Parent");
        });

        modelBuilder.Entity<PlayerMatch>(entity =>
        {
            entity.HasKey(e => e.PlayerMatchId).HasName("PK__PlayerMa__0D8800C69D3EE118");

            entity.ToTable("PlayerMatch");

            entity.Property(e => e.PlayerMatchId).HasColumnName("PlayerMatchID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.MatchId).HasColumnName("MatchID");

            entity.HasOne(d => d.Athlete).WithMany(p => p.PlayerMatches)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK__PlayerMat__Athle__4F7CD00D");

            entity.HasOne(d => d.Match).WithMany(p => p.PlayerMatches)
                .HasForeignKey(d => d.MatchId)
                .HasConstraintName("FK__PlayerMat__Match__5070F446");
        });

        modelBuilder.Entity<PlayerStatistic>(entity =>
        {
            entity.HasKey(e => e.StatId).HasName("PK__PlayerSt__3A162D1ECBC56164");

            entity.Property(e => e.StatId).HasColumnName("StatID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.MatchId).HasColumnName("MatchID");
            entity.Property(e => e.MatchRating).HasColumnType("decimal(3, 1)");

            entity.HasOne(d => d.Athlete).WithMany(p => p.PlayerStatistics)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK__PlayerSta__Athle__534D60F1");

            entity.HasOne(d => d.Match).WithMany(p => p.PlayerStatistics)
                .HasForeignKey(d => d.MatchId)
                .HasConstraintName("FK__PlayerSta__Match__5441852A");
        });

        modelBuilder.Entity<RecruitmentOffer>(entity =>
        {
            entity.HasKey(e => e.OfferId);

            entity.ToTable("RecruitmentOffer");

            entity.HasIndex(e => e.AthleteId, "IX_RecruitmentOffer_AthleteID");

            entity.HasIndex(e => e.ScoutId, "IX_RecruitmentOffer_ScoutID");

            entity.Property(e => e.OfferId).HasColumnName("OfferID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.AttachmentUrl).HasMaxLength(500);
            entity.Property(e => e.DateResponded).HasColumnType("datetime");
            entity.Property(e => e.DateSent)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.OfferMessage)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ScoutId).HasColumnName("ScoutID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pending");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Athlete).WithMany(p => p.RecruitmentOffers)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK_RecruitmentOffer_Athlete");

            entity.HasOne(d => d.Scout).WithMany(p => p.RecruitmentOffers)
                .HasForeignKey(d => d.ScoutId)
                .HasConstraintName("FK_RecruitmentOffer_Scout");
        });

        modelBuilder.Entity<Scout>(entity =>
        {
            entity.ToTable("Scout");

            entity.HasIndex(e => e.UserId, "UQ_Scout_UserID")
                .IsUnique()
                .HasFilter("([UserID] IS NOT NULL)");

            entity.Property(e => e.ScoutId).HasColumnName("ScoutID");
            entity.Property(e => e.About)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ContactInfo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Organization)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProfilePhoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.SportFocus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.Scout)
                .HasForeignKey<Scout>(d => d.UserId)
                .HasConstraintName("FK_Scout_User");
        });

        modelBuilder.Entity<ScoutFavorite>(entity =>
        {
            entity.ToTable("ScoutFavorite");

            entity.HasIndex(e => e.ScoutId, "IX_ScoutFavorite_ScoutID");

            entity.HasIndex(e => new { e.ScoutId, e.AthleteId }, "UQ_ScoutFavorite").IsUnique();

            entity.Property(e => e.ScoutFavoriteId).HasColumnName("ScoutFavoriteID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.FavoritedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ScoutId).HasColumnName("ScoutID");

            entity.HasOne(d => d.Athlete).WithMany(p => p.ScoutFavorites)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK_ScoutFavorite_Athlete");

            entity.HasOne(d => d.Scout).WithMany(p => p.ScoutFavorites)
                .HasForeignKey(d => d.ScoutId)
                .HasConstraintName("FK_ScoutFavorite_Scout");
        });

        modelBuilder.Entity<ScoutFilter>(entity =>
        {
            entity.HasKey(e => e.FilterId);

            entity.ToTable("ScoutFilter");

            entity.HasIndex(e => e.ScoutId, "IX_ScoutFilter_ScoutID");

            entity.Property(e => e.FilterId).HasColumnName("FilterID");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Region)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ScoutId).HasColumnName("ScoutID");
            entity.Property(e => e.Sport)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Scout).WithMany(p => p.ScoutFilters)
                .HasForeignKey(d => d.ScoutId)
                .HasConstraintName("FK_ScoutFilter_Scout");
        });

        modelBuilder.Entity<ScoutView>(entity =>
        {
            entity.ToTable("ScoutView");

            entity.HasIndex(e => e.AthleteId, "IX_ScoutView_AthleteID");

            entity.HasIndex(e => e.ScoutId, "IX_ScoutView_ScoutID");

            entity.Property(e => e.ScoutViewId).HasColumnName("ScoutViewID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.ScoutId).HasColumnName("ScoutID");
            entity.Property(e => e.ViewedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Athlete).WithMany(p => p.ScoutViews)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK_ScoutView_Athlete");

            entity.HasOne(d => d.Scout).WithMany(p => p.ScoutViews)
                .HasForeignKey(d => d.ScoutId)
                .HasConstraintName("FK_ScoutView_Scout");
        });

        modelBuilder.Entity<ScoutWatchlist>(entity =>
        {
            entity.HasKey(e => e.ScoutWatchlistId).HasName("PK__ScoutWat__B1541E1CF7A05527");

            entity.ToTable("ScoutWatchlist");

            entity.HasIndex(e => new { e.ScoutId, e.AthleteId }, "UQ_ScoutWatchlist").IsUnique();

            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.DateAdded)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ScoutId).HasColumnName("ScoutID");
            entity.Property(e => e.Tag).HasMaxLength(30);

            entity.HasOne(d => d.Athlete).WithMany(p => p.ScoutWatchlists)
                .HasForeignKey(d => d.AthleteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ScoutWatc__Athle__3A4CA8FD");

            entity.HasOne(d => d.Scout).WithMany(p => p.ScoutWatchlists)
                .HasForeignKey(d => d.ScoutId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ScoutWatc__Scout__395884C4");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Team");

            entity.HasIndex(e => e.CoachId, "UQ_Team_CoachID").IsUnique();

            entity.HasIndex(e => e.InviteCode, "UQ_Team_InviteCode").IsUnique();

            entity.Property(e => e.TeamId).HasColumnName("TeamID");
            entity.Property(e => e.CoachId).HasColumnName("CoachID");
            entity.Property(e => e.InviteCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TeamName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Coach).WithOne(p => p.Team)
                .HasForeignKey<Team>(d => d.CoachId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Team_Coach");
        });

        modelBuilder.Entity<TeamLeague>(entity =>
        {
            entity.ToTable("TeamLeague");

            entity.HasIndex(e => new { e.TeamId, e.LeagueId }, "UQ_TeamLeague").IsUnique();

            entity.Property(e => e.TeamLeagueId).HasColumnName("TeamLeagueID");
            entity.Property(e => e.DateJoined)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LeagueId).HasColumnName("LeagueID");
            entity.Property(e => e.TeamId).HasColumnName("TeamID");

            entity.HasOne(d => d.League).WithMany(p => p.TeamLeagues)
                .HasForeignKey(d => d.LeagueId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeamLeague_League");

            entity.HasOne(d => d.Team).WithMany(p => p.TeamLeagues)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("FK_TeamLeague_Team");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC93110821");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534C67CBCAE").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserConnection>(entity =>
        {
            entity.HasKey(e => e.ConnectionId);

            entity.ToTable("UserConnection");

            entity.HasIndex(e => e.FollowerUserId, "IX_UserConnection_Follower");

            entity.HasIndex(e => e.FollowingUserId, "IX_UserConnection_Following");

            entity.HasIndex(e => new { e.FollowerUserId, e.FollowingUserId }, "UQ_UserConnection").IsUnique();

            entity.Property(e => e.ConnectionId).HasColumnName("ConnectionID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FollowerUserId).HasColumnName("FollowerUserID");
            entity.Property(e => e.FollowingUserId).HasColumnName("FollowingUserID");

            entity.HasOne(d => d.FollowerUser).WithMany(p => p.UserConnectionFollowerUsers)
                .HasForeignKey(d => d.FollowerUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserConnection_Follower");

            entity.HasOne(d => d.FollowingUser).WithMany(p => p.UserConnectionFollowingUsers)
                .HasForeignKey(d => d.FollowingUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserConnection_Following");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
