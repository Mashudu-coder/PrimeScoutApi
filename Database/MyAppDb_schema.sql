IF DB_ID(N'MyAppDb') IS NULL CREATE DATABASE [MyAppDb];
GO
USE [MyAppDb];
GO
/****** Object:  Table [dbo].[Athlete]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Athlete](
	[AthleteID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[Name] [varchar](100) NULL,
	[DateOfBirth] [date] NULL,
	[Sport] [varchar](50) NULL,
	[Position] [varchar](50) NULL,
	[CareerProgression] [text] NULL,
	[ProfilePhoto] [varchar](255) NULL,
	[Verified] [bit] NULL,
	[ParentID] [int] NULL,
	[TeamID] [int] NULL,
	[Region] [varchar](100) NULL,
	[About] [nvarchar](max) NULL,
	[JerseyNumber] [int] NULL,
	[AccountLocked] [bit] NOT NULL,
	[Recommended] [bit] NOT NULL,
	[DominantSide] [nvarchar](10) NULL,
PRIMARY KEY CLUSTERED 
(
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Coach]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Coach](
	[CoachID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[Name] [varchar](100) NULL,
	[Affiliation] [varchar](100) NULL,
	[ProfilePhoto] [varchar](255) NULL,
	[About] [varchar](1000) NULL,
PRIMARY KEY CLUSTERED 
(
	[CoachID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[League]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[League](
	[LeagueID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NULL,
	[Region] [varchar](50) NULL,
	[Season] [varchar](50) NULL,
	[LeagueAdminID] [int] NULL,
	[StartDate] [date] NULL,
	[Venue] [nvarchar](200) NULL,
	[CreatedDate] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LeagueID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LeagueAdmin]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LeagueAdmin](
	[LeagueAdminID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Organization] [nvarchar](200) NULL,
 CONSTRAINT [PK_LeagueAdmin] PRIMARY KEY CLUSTERED 
(
	[LeagueAdminID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Match]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Match](
	[MatchID] [int] IDENTITY(1,1) NOT NULL,
	[LeagueID] [int] NULL,
	[MatchDate] [date] NULL,
	[MatchLocation] [varchar](100) NULL,
	[VerifiedStatus] [bit] NULL,
	[VerifiedByCoachID] [int] NULL,
	[OpponentTeam] [varchar](100) NULL,
	[MatchType] [varchar](20) NULL,
	[CreatedByCoachID] [int] NULL,
	[YourScore] [int] NULL,
	[OpponentScore] [int] NULL,
	[Result] [varchar](10) NULL,
	[MatchNotes] [varchar](1000) NULL,
	[HomeTeamId] [int] NULL,
	[AwayTeamId] [int] NULL,
	[HomeScore] [int] NULL,
	[AwayScore] [int] NULL,
	[FixtureStatus] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MatchID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Media]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Media](
	[MediaID] [int] IDENTITY(1,1) NOT NULL,
	[AthleteID] [int] NULL,
	[FileType] [varchar](50) NULL,
	[FileSize] [int] NULL,
	[UploadDate] [datetime] NULL,
	[FileURL] [varchar](255) NULL,
	[Verified] [bit] NULL,
	[VerifiedByCoachID] [int] NULL,
	[Caption] [varchar](500) NULL,
	[Rejected] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MediaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MediaComment]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MediaComment](
	[MediaCommentID] [int] IDENTITY(1,1) NOT NULL,
	[MediaID] [int] NOT NULL,
	[AthleteID] [int] NOT NULL,
	[CommentText] [varchar](500) NOT NULL,
	[CommentDate] [datetime] NOT NULL,
 CONSTRAINT [PK_MediaComment] PRIMARY KEY CLUSTERED 
(
	[MediaCommentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MediaLike]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MediaLike](
	[MediaLikeID] [int] IDENTITY(1,1) NOT NULL,
	[MediaID] [int] NOT NULL,
	[AthleteID] [int] NOT NULL,
	[LikedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_MediaLike] PRIMARY KEY CLUSTERED 
(
	[MediaLikeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_MediaLike] UNIQUE NONCLUSTERED 
(
	[MediaID] ASC,
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Messages]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Messages](
	[MessageID] [int] IDENTITY(1,1) NOT NULL,
	[SenderID] [int] NULL,
	[ReceiverID] [int] NULL,
	[MessageText] [text] NULL,
	[DateSent] [datetime] NULL,
	[IsRead] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MessageID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Notifications]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Notifications](
	[NotificationID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[Message] [text] NULL,
	[DateCreated] [datetime] NULL,
	[Title] [varchar](200) NULL,
	[Type] [varchar](50) NULL,
	[RelatedId] [int] NULL,
	[IsRead] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[NotificationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Parent]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Parent](
	[ParentID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[Name] [varchar](100) NULL,
	[ContactInfo] [varchar](100) NULL,
	[ConsentStatus] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[ParentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ParentLinkRequest]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ParentLinkRequest](
	[RequestID] [int] IDENTITY(1,1) NOT NULL,
	[AthleteID] [int] NOT NULL,
	[ParentID] [int] NOT NULL,
	[Status] [nvarchar](20) NOT NULL,
	[DateRequested] [datetime] NOT NULL,
	[DateResponded] [datetime] NULL,
 CONSTRAINT [PK_ParentLinkRequest] PRIMARY KEY CLUSTERED 
(
	[RequestID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PlayerMatch]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PlayerMatch](
	[PlayerMatchID] [int] IDENTITY(1,1) NOT NULL,
	[AthleteID] [int] NULL,
	[MatchID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[PlayerMatchID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PlayerStatistics]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PlayerStatistics](
	[StatID] [int] IDENTITY(1,1) NOT NULL,
	[AthleteID] [int] NULL,
	[MatchID] [int] NULL,
	[Goals] [int] NULL,
	[Assists] [int] NULL,
	[MinutesPlayed] [int] NULL,
	[MatchRating] [decimal](3, 1) NULL,
	[Cards] [int] NULL,
	[Verified] [bit] NOT NULL,
	[Rejected] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[StatID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RecruitmentOffer]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecruitmentOffer](
	[OfferID] [int] IDENTITY(1,1) NOT NULL,
	[ScoutID] [int] NOT NULL,
	[AthleteID] [int] NOT NULL,
	[OfferMessage] [varchar](1000) NULL,
	[Status] [varchar](20) NOT NULL,
	[RequiresParentConsent] [bit] NOT NULL,
	[ParentApproved] [bit] NULL,
	[DateSent] [datetime] NOT NULL,
	[DateResponded] [datetime] NULL,
	[Title] [nvarchar](200) NULL,
	[EventDate] [date] NULL,
	[Location] [nvarchar](200) NULL,
	[AttachmentUrl] [nvarchar](500) NULL,
 CONSTRAINT [PK_RecruitmentOffer] PRIMARY KEY CLUSTERED 
(
	[OfferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Scout]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Scout](
	[ScoutID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[Name] [varchar](100) NULL,
	[Organization] [varchar](100) NULL,
	[SportFocus] [varchar](50) NULL,
	[ContactInfo] [varchar](100) NULL,
	[ProfilePhoto] [varchar](255) NULL,
	[About] [varchar](1000) NULL,
 CONSTRAINT [PK_Scout] PRIMARY KEY CLUSTERED 
(
	[ScoutID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ScoutFavorite]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ScoutFavorite](
	[ScoutFavoriteID] [int] IDENTITY(1,1) NOT NULL,
	[ScoutID] [int] NOT NULL,
	[AthleteID] [int] NOT NULL,
	[FavoritedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_ScoutFavorite] PRIMARY KEY CLUSTERED 
(
	[ScoutFavoriteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_ScoutFavorite] UNIQUE NONCLUSTERED 
(
	[ScoutID] ASC,
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ScoutFilter]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ScoutFilter](
	[FilterID] [int] IDENTITY(1,1) NOT NULL,
	[ScoutID] [int] NOT NULL,
	[Sport] [varchar](50) NULL,
	[Position] [varchar](50) NULL,
	[MinAge] [int] NULL,
	[MaxAge] [int] NULL,
	[Region] [varchar](50) NULL,
 CONSTRAINT [PK_ScoutFilter] PRIMARY KEY CLUSTERED 
(
	[FilterID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ScoutView]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ScoutView](
	[ScoutViewID] [int] IDENTITY(1,1) NOT NULL,
	[ScoutID] [int] NOT NULL,
	[AthleteID] [int] NOT NULL,
	[ViewedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_ScoutView] PRIMARY KEY CLUSTERED 
(
	[ScoutViewID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ScoutWatchlist]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ScoutWatchlist](
	[ScoutWatchlistId] [int] IDENTITY(1,1) NOT NULL,
	[ScoutID] [int] NOT NULL,
	[AthleteID] [int] NOT NULL,
	[Tag] [nvarchar](30) NULL,
	[DateAdded] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ScoutWatchlistId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_ScoutWatchlist] UNIQUE NONCLUSTERED 
(
	[ScoutID] ASC,
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Team]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Team](
	[TeamID] [int] IDENTITY(1,1) NOT NULL,
	[CoachID] [int] NOT NULL,
	[TeamName] [varchar](100) NULL,
	[InviteCode] [varchar](20) NOT NULL,
 CONSTRAINT [PK_Team] PRIMARY KEY CLUSTERED 
(
	[TeamID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Team_CoachID] UNIQUE NONCLUSTERED 
(
	[CoachID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Team_InviteCode] UNIQUE NONCLUSTERED 
(
	[InviteCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TeamLeague]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TeamLeague](
	[TeamLeagueID] [int] IDENTITY(1,1) NOT NULL,
	[TeamID] [int] NOT NULL,
	[LeagueID] [int] NOT NULL,
	[DateJoined] [datetime] NOT NULL,
 CONSTRAINT [PK_TeamLeague] PRIMARY KEY CLUSTERED 
(
	[TeamLeagueID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_TeamLeague] UNIQUE NONCLUSTERED 
(
	[TeamID] ASC,
	[LeagueID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserConnection]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserConnection](
	[ConnectionID] [int] IDENTITY(1,1) NOT NULL,
	[FollowerUserID] [int] NOT NULL,
	[FollowingUserID] [int] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_UserConnection] PRIMARY KEY CLUSTERED 
(
	[ConnectionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_UserConnection] UNIQUE NONCLUSTERED 
(
	[FollowerUserID] ASC,
	[FollowingUserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 30/11/2026 11:07:09 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[Email] [varchar](100) NOT NULL,
	[Password] [varchar](255) NOT NULL,
	[Role] [varchar](20) NULL,
	[Status] [varchar](20) NULL,
	[LastLogin] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_Athlete_TeamID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_Athlete_TeamID] ON [dbo].[Athlete]
(
	[TeamID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Match_CreatedByCoachID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_Match_CreatedByCoachID] ON [dbo].[Match]
(
	[CreatedByCoachID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_MediaComment_AthleteID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_MediaComment_AthleteID] ON [dbo].[MediaComment]
(
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_MediaComment_MediaID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_MediaComment_MediaID] ON [dbo].[MediaComment]
(
	[MediaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_MediaLike_AthleteID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_MediaLike_AthleteID] ON [dbo].[MediaLike]
(
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_MediaLike_MediaID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_MediaLike_MediaID] ON [dbo].[MediaLike]
(
	[MediaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RecruitmentOffer_AthleteID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_RecruitmentOffer_AthleteID] ON [dbo].[RecruitmentOffer]
(
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RecruitmentOffer_ScoutID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_RecruitmentOffer_ScoutID] ON [dbo].[RecruitmentOffer]
(
	[ScoutID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_Scout_UserID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Scout_UserID] ON [dbo].[Scout]
(
	[UserID] ASC
)
WHERE ([UserID] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ScoutFavorite_ScoutID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_ScoutFavorite_ScoutID] ON [dbo].[ScoutFavorite]
(
	[ScoutID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ScoutFilter_ScoutID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_ScoutFilter_ScoutID] ON [dbo].[ScoutFilter]
(
	[ScoutID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ScoutView_AthleteID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_ScoutView_AthleteID] ON [dbo].[ScoutView]
(
	[AthleteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ScoutView_ScoutID]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_ScoutView_ScoutID] ON [dbo].[ScoutView]
(
	[ScoutID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_UserConnection_Follower]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_UserConnection_Follower] ON [dbo].[UserConnection]
(
	[FollowerUserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_UserConnection_Following]    Script Date: 30/11/2026 11:07:09 ******/
CREATE NONCLUSTERED INDEX [IX_UserConnection_Following] ON [dbo].[UserConnection]
(
	[FollowingUserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Athlete] ADD  DEFAULT ((0)) FOR [Verified]
GO
ALTER TABLE [dbo].[Athlete] ADD  DEFAULT ((0)) FOR [AccountLocked]
GO
ALTER TABLE [dbo].[Athlete] ADD  DEFAULT ((0)) FOR [Recommended]
GO
ALTER TABLE [dbo].[League] ADD  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[Match] ADD  DEFAULT ((0)) FOR [VerifiedStatus]
GO
ALTER TABLE [dbo].[Match] ADD  DEFAULT ('Scheduled') FOR [FixtureStatus]
GO
ALTER TABLE [dbo].[Media] ADD  DEFAULT ((0)) FOR [Verified]
GO
ALTER TABLE [dbo].[Media] ADD  DEFAULT ((0)) FOR [Rejected]
GO
ALTER TABLE [dbo].[MediaComment] ADD  DEFAULT (getdate()) FOR [CommentDate]
GO
ALTER TABLE [dbo].[MediaLike] ADD  DEFAULT (getdate()) FOR [LikedDate]
GO
ALTER TABLE [dbo].[Messages] ADD  DEFAULT (getdate()) FOR [DateSent]
GO
ALTER TABLE [dbo].[Messages] ADD  DEFAULT ((0)) FOR [IsRead]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT ((0)) FOR [IsRead]
GO
ALTER TABLE [dbo].[ParentLinkRequest] ADD  DEFAULT ('Pending') FOR [Status]
GO
ALTER TABLE [dbo].[ParentLinkRequest] ADD  DEFAULT (getdate()) FOR [DateRequested]
GO
ALTER TABLE [dbo].[PlayerStatistics] ADD  DEFAULT ((0)) FOR [Verified]
GO
ALTER TABLE [dbo].[PlayerStatistics] ADD  DEFAULT ((0)) FOR [Rejected]
GO
ALTER TABLE [dbo].[RecruitmentOffer] ADD  DEFAULT ('Pending') FOR [Status]
GO
ALTER TABLE [dbo].[RecruitmentOffer] ADD  DEFAULT ((0)) FOR [RequiresParentConsent]
GO
ALTER TABLE [dbo].[RecruitmentOffer] ADD  DEFAULT (getdate()) FOR [DateSent]
GO
ALTER TABLE [dbo].[ScoutFavorite] ADD  DEFAULT (getdate()) FOR [FavoritedDate]
GO
ALTER TABLE [dbo].[ScoutView] ADD  DEFAULT (getdate()) FOR [ViewedDate]
GO
ALTER TABLE [dbo].[ScoutWatchlist] ADD  DEFAULT (getdate()) FOR [DateAdded]
GO
ALTER TABLE [dbo].[TeamLeague] ADD  DEFAULT (getdate()) FOR [DateJoined]
GO
ALTER TABLE [dbo].[UserConnection] ADD  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[Athlete]  WITH CHECK ADD FOREIGN KEY([ParentID])
REFERENCES [dbo].[Parent] ([ParentID])
GO
ALTER TABLE [dbo].[Athlete]  WITH CHECK ADD FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Athlete]  WITH CHECK ADD  CONSTRAINT [FK_Athlete_Team] FOREIGN KEY([TeamID])
REFERENCES [dbo].[Team] ([TeamID])
GO
ALTER TABLE [dbo].[Athlete] CHECK CONSTRAINT [FK_Athlete_Team]
GO
ALTER TABLE [dbo].[Coach]  WITH CHECK ADD FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[League]  WITH CHECK ADD  CONSTRAINT [FK_League_LeagueAdmin] FOREIGN KEY([LeagueAdminID])
REFERENCES [dbo].[LeagueAdmin] ([LeagueAdminID])
GO
ALTER TABLE [dbo].[League] CHECK CONSTRAINT [FK_League_LeagueAdmin]
GO
ALTER TABLE [dbo].[LeagueAdmin]  WITH CHECK ADD  CONSTRAINT [FK_LeagueAdmin_User] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[LeagueAdmin] CHECK CONSTRAINT [FK_LeagueAdmin_User]
GO
ALTER TABLE [dbo].[Match]  WITH CHECK ADD FOREIGN KEY([LeagueID])
REFERENCES [dbo].[League] ([LeagueID])
GO
ALTER TABLE [dbo].[Match]  WITH CHECK ADD FOREIGN KEY([VerifiedByCoachID])
REFERENCES [dbo].[Coach] ([CoachID])
GO
ALTER TABLE [dbo].[Match]  WITH CHECK ADD  CONSTRAINT [FK_Match_AwayTeam] FOREIGN KEY([AwayTeamId])
REFERENCES [dbo].[Team] ([TeamID])
GO
ALTER TABLE [dbo].[Match] CHECK CONSTRAINT [FK_Match_AwayTeam]
GO
ALTER TABLE [dbo].[Match]  WITH CHECK ADD  CONSTRAINT [FK_Match_CreatedByCoach] FOREIGN KEY([CreatedByCoachID])
REFERENCES [dbo].[Coach] ([CoachID])
GO
ALTER TABLE [dbo].[Match] CHECK CONSTRAINT [FK_Match_CreatedByCoach]
GO
ALTER TABLE [dbo].[Match]  WITH CHECK ADD  CONSTRAINT [FK_Match_HomeTeam] FOREIGN KEY([HomeTeamId])
REFERENCES [dbo].[Team] ([TeamID])
GO
ALTER TABLE [dbo].[Match] CHECK CONSTRAINT [FK_Match_HomeTeam]
GO
ALTER TABLE [dbo].[Media]  WITH CHECK ADD FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
GO
ALTER TABLE [dbo].[Media]  WITH CHECK ADD FOREIGN KEY([VerifiedByCoachID])
REFERENCES [dbo].[Coach] ([CoachID])
GO
ALTER TABLE [dbo].[MediaComment]  WITH CHECK ADD  CONSTRAINT [FK_MediaComment_Athlete] FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MediaComment] CHECK CONSTRAINT [FK_MediaComment_Athlete]
GO
ALTER TABLE [dbo].[MediaComment]  WITH CHECK ADD  CONSTRAINT [FK_MediaComment_Media] FOREIGN KEY([MediaID])
REFERENCES [dbo].[Media] ([MediaID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MediaComment] CHECK CONSTRAINT [FK_MediaComment_Media]
GO
ALTER TABLE [dbo].[MediaLike]  WITH CHECK ADD  CONSTRAINT [FK_MediaLike_Athlete] FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MediaLike] CHECK CONSTRAINT [FK_MediaLike_Athlete]
GO
ALTER TABLE [dbo].[MediaLike]  WITH CHECK ADD  CONSTRAINT [FK_MediaLike_Media] FOREIGN KEY([MediaID])
REFERENCES [dbo].[Media] ([MediaID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MediaLike] CHECK CONSTRAINT [FK_MediaLike_Media]
GO
ALTER TABLE [dbo].[Messages]  WITH CHECK ADD FOREIGN KEY([ReceiverID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Messages]  WITH CHECK ADD FOREIGN KEY([SenderID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Notifications]  WITH CHECK ADD FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Parent]  WITH CHECK ADD FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[ParentLinkRequest]  WITH CHECK ADD  CONSTRAINT [FK_ParentLinkRequest_Athlete] FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ParentLinkRequest] CHECK CONSTRAINT [FK_ParentLinkRequest_Athlete]
GO
ALTER TABLE [dbo].[ParentLinkRequest]  WITH CHECK ADD  CONSTRAINT [FK_ParentLinkRequest_Parent] FOREIGN KEY([ParentID])
REFERENCES [dbo].[Parent] ([ParentID])
GO
ALTER TABLE [dbo].[ParentLinkRequest] CHECK CONSTRAINT [FK_ParentLinkRequest_Parent]
GO
ALTER TABLE [dbo].[PlayerMatch]  WITH CHECK ADD FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
GO
ALTER TABLE [dbo].[PlayerMatch]  WITH CHECK ADD FOREIGN KEY([MatchID])
REFERENCES [dbo].[Match] ([MatchID])
GO
ALTER TABLE [dbo].[PlayerStatistics]  WITH CHECK ADD FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
GO
ALTER TABLE [dbo].[PlayerStatistics]  WITH CHECK ADD FOREIGN KEY([MatchID])
REFERENCES [dbo].[Match] ([MatchID])
GO
ALTER TABLE [dbo].[RecruitmentOffer]  WITH CHECK ADD  CONSTRAINT [FK_RecruitmentOffer_Athlete] FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RecruitmentOffer] CHECK CONSTRAINT [FK_RecruitmentOffer_Athlete]
GO
ALTER TABLE [dbo].[RecruitmentOffer]  WITH CHECK ADD  CONSTRAINT [FK_RecruitmentOffer_Scout] FOREIGN KEY([ScoutID])
REFERENCES [dbo].[Scout] ([ScoutID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RecruitmentOffer] CHECK CONSTRAINT [FK_RecruitmentOffer_Scout]
GO
ALTER TABLE [dbo].[Scout]  WITH CHECK ADD  CONSTRAINT [FK_Scout_User] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Scout] CHECK CONSTRAINT [FK_Scout_User]
GO
ALTER TABLE [dbo].[ScoutFavorite]  WITH CHECK ADD  CONSTRAINT [FK_ScoutFavorite_Athlete] FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ScoutFavorite] CHECK CONSTRAINT [FK_ScoutFavorite_Athlete]
GO
ALTER TABLE [dbo].[ScoutFavorite]  WITH CHECK ADD  CONSTRAINT [FK_ScoutFavorite_Scout] FOREIGN KEY([ScoutID])
REFERENCES [dbo].[Scout] ([ScoutID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ScoutFavorite] CHECK CONSTRAINT [FK_ScoutFavorite_Scout]
GO
ALTER TABLE [dbo].[ScoutFilter]  WITH CHECK ADD  CONSTRAINT [FK_ScoutFilter_Scout] FOREIGN KEY([ScoutID])
REFERENCES [dbo].[Scout] ([ScoutID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ScoutFilter] CHECK CONSTRAINT [FK_ScoutFilter_Scout]
GO
ALTER TABLE [dbo].[ScoutView]  WITH CHECK ADD  CONSTRAINT [FK_ScoutView_Athlete] FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ScoutView] CHECK CONSTRAINT [FK_ScoutView_Athlete]
GO
ALTER TABLE [dbo].[ScoutView]  WITH CHECK ADD  CONSTRAINT [FK_ScoutView_Scout] FOREIGN KEY([ScoutID])
REFERENCES [dbo].[Scout] ([ScoutID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ScoutView] CHECK CONSTRAINT [FK_ScoutView_Scout]
GO
ALTER TABLE [dbo].[ScoutWatchlist]  WITH CHECK ADD FOREIGN KEY([AthleteID])
REFERENCES [dbo].[Athlete] ([AthleteID])
GO
ALTER TABLE [dbo].[ScoutWatchlist]  WITH CHECK ADD FOREIGN KEY([ScoutID])
REFERENCES [dbo].[Scout] ([ScoutID])
GO
ALTER TABLE [dbo].[Team]  WITH CHECK ADD  CONSTRAINT [FK_Team_Coach] FOREIGN KEY([CoachID])
REFERENCES [dbo].[Coach] ([CoachID])
GO
ALTER TABLE [dbo].[Team] CHECK CONSTRAINT [FK_Team_Coach]
GO
ALTER TABLE [dbo].[TeamLeague]  WITH CHECK ADD  CONSTRAINT [FK_TeamLeague_League] FOREIGN KEY([LeagueID])
REFERENCES [dbo].[League] ([LeagueID])
GO
ALTER TABLE [dbo].[TeamLeague] CHECK CONSTRAINT [FK_TeamLeague_League]
GO
ALTER TABLE [dbo].[TeamLeague]  WITH CHECK ADD  CONSTRAINT [FK_TeamLeague_Team] FOREIGN KEY([TeamID])
REFERENCES [dbo].[Team] ([TeamID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[TeamLeague] CHECK CONSTRAINT [FK_TeamLeague_Team]
GO
ALTER TABLE [dbo].[UserConnection]  WITH CHECK ADD  CONSTRAINT [FK_UserConnection_Follower] FOREIGN KEY([FollowerUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[UserConnection] CHECK CONSTRAINT [FK_UserConnection_Follower]
GO
ALTER TABLE [dbo].[UserConnection]  WITH CHECK ADD  CONSTRAINT [FK_UserConnection_Following] FOREIGN KEY([FollowingUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[UserConnection] CHECK CONSTRAINT [FK_UserConnection_Following]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [CK_Users_Role] CHECK  (([Role]='LeagueAdmin' OR [Role]='Scout' OR [Role]='Parent' OR [Role]='Coach' OR [Role]='Athlete'))
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [CK_Users_Role]
GO
