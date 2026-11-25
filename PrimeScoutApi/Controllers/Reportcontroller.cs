// File location in the project: Controllers/ReportsController.cs
// This controller is the home for all role-based reports — Scout is built
// first; Coach (match history + player performance) and League Admin
// (standings) reports get added here next as their own endpoints.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.ReportDtos;
using PrimeScoutApi.Services;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly PrimeScoutContext _context;
        private readonly ReportService _reportService;

        public ReportsController(PrimeScoutContext context, ReportService reportService)
        {
            _context = context;
            _reportService = reportService;
        }

        private async Task<Scout?> GetCurrentScoutAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Scouts.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        private async Task<Coach?> GetCurrentCoachAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        private async Task<LeagueAdmin?> GetCurrentLeagueAdminAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.LeagueAdmins.FirstOrDefaultAsync(l => l.UserId == userId);
        }

        //====================================================
        // GET: api/Reports/scout
        // Builds a configurable PDF/Excel scouting report for the signed-in
        // Scout. The athlete set (Watchlist/Favorites/Scouted), the date
        // range, region/sport/position, and a minimum-rating floor are all
        // caller-controlled via query-string filters (ScoutReportFilterDto).
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("scout")]
        public async Task<IActionResult> GenerateScoutReport([FromQuery] ScoutReportFilterDto filter)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            // ---- 1. Resolve the base athlete set from the chosen scope ----
            List<int> athleteIds;
            var tagsByAthlete = new Dictionary<int, string?>();
            var scope = (filter.Scope ?? "Watchlist").Trim();

            if (scope.Equals("Favorites", StringComparison.OrdinalIgnoreCase))
            {
                athleteIds = await _context.ScoutFavorites
                    .Where(f => f.ScoutId == scout.ScoutId)
                    .Select(f => f.AthleteId)
                    .ToListAsync();
            }
            else if (scope.Equals("Scouted", StringComparison.OrdinalIgnoreCase))
            {
                athleteIds = await _context.ScoutViews
                    .Where(v => v.ScoutId == scout.ScoutId)
                    .Select(v => v.AthleteId)
                    .Distinct()
                    .ToListAsync();
            }
            else // "Watchlist" (default)
            {
                var watchlistQuery = _context.ScoutWatchlists.Where(w => w.ScoutId == scout.ScoutId);

                if (!string.IsNullOrWhiteSpace(filter.Tag))
                    watchlistQuery = watchlistQuery.Where(w => w.Tag == filter.Tag);

                var watchlistEntries = await watchlistQuery
                    .Select(w => new { w.AthleteId, w.Tag })
                    .ToListAsync();

                athleteIds = watchlistEntries.Select(w => w.AthleteId).ToList();
                foreach (var entry in watchlistEntries)
                    tagsByAthlete[entry.AthleteId] = entry.Tag;
            }

            if (athleteIds.Count == 0)
                return NotFound("No athletes match the selected scope. Try shortlisting or favoriting athletes first.");

            // ---- 2. Athlete-level filters (region / sport / position) ----
            var athleteQuery = _context.Athletes.Where(a => athleteIds.Contains(a.AthleteId));

            if (!string.IsNullOrWhiteSpace(filter.Region))
                athleteQuery = athleteQuery.Where(a => a.Region != null && a.Region.Contains(filter.Region));

            if (!string.IsNullOrWhiteSpace(filter.Sport))
                athleteQuery = athleteQuery.Where(a => a.Sport == filter.Sport);

            if (!string.IsNullOrWhiteSpace(filter.Position))
                athleteQuery = athleteQuery.Where(a => a.Position != null && a.Position.Contains(filter.Position));

            var athletes = await athleteQuery.ToListAsync();

            // ---- 3. Per-athlete match history within the date range ----
            var reportAthletes = new List<ScoutReportAthleteDto>();

            foreach (var athlete in athletes)
            {
                var stats = await _context.PlayerStatistics
                    .Where(s => s.AthleteId == athlete.AthleteId && s.Verified)
                    .Select(s => new
                    {
                        s.Goals,
                        s.Assists,
                        s.MinutesPlayed,
                        s.MatchRating,
                        s.Cards,
                        MatchDate = s.Match!.MatchDate,
                        OpponentTeam = s.Match!.OpponentTeam,
                        MatchType = s.Match!.MatchType
                    })
                    .ToListAsync();

                if (filter.DateFrom is not null)
                    stats = stats.Where(s => s.MatchDate is not null && s.MatchDate >= filter.DateFrom).ToList();

                if (filter.DateTo is not null)
                    stats = stats.Where(s => s.MatchDate is not null && s.MatchDate <= filter.DateTo).ToList();

                var ratings = stats.Where(s => s.MatchRating is not null).Select(s => s.MatchRating!.Value).ToList();
                double? avgRating = ratings.Count > 0 ? (double)ratings.Average() : null;

                if (filter.MinimumRating is not null && (avgRating is null || avgRating < filter.MinimumRating))
                    continue; // below the ratings floor — excluded from the report entirely

                reportAthletes.Add(new ScoutReportAthleteDto
                {
                    AthleteId = athlete.AthleteId,
                    Name = athlete.Name,
                    Sport = athlete.Sport,
                    Position = athlete.Position,
                    Region = athlete.Region,
                    Verified = athlete.Verified ?? false, // Athlete.Verified is bool? in the schema; DTO keeps a plain bool
                    Tag = tagsByAthlete.TryGetValue(athlete.AthleteId, out var t) ? t : null,
                    MatchesPlayed = stats.Count,
                    TotalGoals = stats.Sum(s => s.Goals ?? 0),
                    TotalAssists = stats.Sum(s => s.Assists ?? 0),
                    AverageRating = avgRating.HasValue ? Math.Round(avgRating.Value, 1) : null,
                    MatchHistory = stats
                        .OrderByDescending(s => s.MatchDate)
                        .Select(s => new ScoutReportMatchEntryDto
                        {
                            MatchDate = s.MatchDate,
                            OpponentTeam = s.OpponentTeam,
                            MatchType = s.MatchType,
                            Goals = s.Goals,
                            Assists = s.Assists,
                            MinutesPlayed = s.MinutesPlayed,
                            MatchRating = s.MatchRating,
                            Cards = s.Cards
                        })
                        .ToList()
                });
            }

            if (reportAthletes.Count == 0)
                return NotFound("No athletes match all of the selected filters.");

            // ---- 4. Build the readable filter summary shown on the report ----
            var summaryParts = new List<string> { $"Scope: {scope}" };
            if (!string.IsNullOrWhiteSpace(filter.Tag)) summaryParts.Add($"Tag: {filter.Tag}");
            if (filter.DateFrom is not null) summaryParts.Add($"From: {filter.DateFrom:dd MMM yyyy}");
            if (filter.DateTo is not null) summaryParts.Add($"To: {filter.DateTo:dd MMM yyyy}");
            if (!string.IsNullOrWhiteSpace(filter.Region)) summaryParts.Add($"Region: {filter.Region}");
            if (!string.IsNullOrWhiteSpace(filter.Sport)) summaryParts.Add($"Sport: {filter.Sport}");
            if (!string.IsNullOrWhiteSpace(filter.Position)) summaryParts.Add($"Position: {filter.Position}");
            if (filter.MinimumRating is not null) summaryParts.Add($"Min Rating: {filter.MinimumRating}");

            var reportData = new ScoutReportDataDto
            {
                ScoutName = scout.Name ?? "Scout",
                Organization = scout.Organization,
                GeneratedOn = DateTime.Now,
                FilterSummary = summaryParts.Count > 1 ? string.Join("  |  ", summaryParts) : "All athletes, all time",
                Athletes = reportAthletes.OrderByDescending(a => a.AverageRating).ToList()
            };

            // ---- 5. Render in the requested format ----
            var fileNameSafeDate = DateTime.Now.ToString("yyyyMMdd_HHmm");

            if ((filter.Format ?? "pdf").Equals("excel", StringComparison.OrdinalIgnoreCase))
            {
                var bytes = _reportService.GenerateScoutExcel(reportData);
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"PrimeScout_ScoutReport_{fileNameSafeDate}.xlsx");
            }
            else
            {
                var bytes = _reportService.GenerateScoutPdf(reportData);
                return File(bytes, "application/pdf", $"PrimeScout_ScoutReport_{fileNameSafeDate}.pdf");
            }
        }

        //====================================================
        // GET: api/Reports/coach
        // Builds a configurable PDF/Excel report for the signed-in Coach —
        // full team match history plus per-player performance, filterable
        // by date range, match type, and result.
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpGet("coach")]
        public async Task<IActionResult> GenerateCoachReport([FromQuery] CoachReportFilterDto filter)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);

            // ---- 1. Match history, with the requested filters ----
            var matchQuery = _context.Matches.Where(m => m.CreatedByCoachId == coach.CoachId);

            if (filter.DateFrom is not null)
                matchQuery = matchQuery.Where(m => m.MatchDate != null && m.MatchDate >= filter.DateFrom);

            if (filter.DateTo is not null)
                matchQuery = matchQuery.Where(m => m.MatchDate != null && m.MatchDate <= filter.DateTo);

            if (!string.IsNullOrWhiteSpace(filter.MatchType))
                matchQuery = matchQuery.Where(m => m.MatchType == filter.MatchType);

            if (!string.IsNullOrWhiteSpace(filter.Result))
                matchQuery = matchQuery.Where(m => m.Result == filter.Result);

            var matches = await matchQuery.OrderByDescending(m => m.MatchDate).ToListAsync();

            if (matches.Count == 0)
                return NotFound("No matches found for the selected filters.");

            var matchIds = matches.Select(m => m.MatchId).ToHashSet();

            // ---- 2. Per-player performance, scoped to this filtered set of matches ----
            var players = new List<CoachReportPlayerDto>();
            var didNotFeature = new List<CoachReportRosterGapDto>();
            var squadDepth = new List<CoachReportPositionDepthDto>();
            int pendingStatVerifications = 0;

            if (team is not null)
            {
                var athletes = await _context.Athletes.Where(a => a.TeamId == team.TeamId).ToListAsync();

                foreach (var athlete in athletes)
                {
                    // Pull every verified stat for the athlete, then keep only the
                    // ones tied to a match that survived the filters above —
                    // matches the in-memory filtering pattern already used
                    // for the Scout report, and sidesteps any EF translation
                    // quirks around nullable-int Contains() checks.
                    var allStats = await _context.PlayerStatistics
                        .Where(s => s.AthleteId == athlete.AthleteId && s.Verified)
                        .Select(s => new { s.MatchId, s.Goals, s.Assists, s.MatchRating, s.Cards })
                        .ToListAsync();

                    var stats = allStats.Where(s => s.MatchId is not null && matchIds.Contains(s.MatchId.Value)).ToList();

                    if (stats.Count == 0)
                    {
                        // No recorded, verified involvement in any of these
                        // matches — surfaced separately rather than just
                        // vanishing from the report, since "who isn't
                        // getting game time" is its own useful signal.
                        didNotFeature.Add(new CoachReportRosterGapDto
                        {
                            AthleteId = athlete.AthleteId,
                            Name = athlete.Name,
                            Position = athlete.Position
                        });
                        continue;
                    }

                    var ratings = stats.Where(s => s.MatchRating is not null).Select(s => s.MatchRating!.Value).ToList();
                    double? avgRating = ratings.Count > 0 ? (double)ratings.Average() : null;

                    players.Add(new CoachReportPlayerDto
                    {
                        AthleteId = athlete.AthleteId,
                        Name = athlete.Name,
                        Position = athlete.Position,
                        Verified = athlete.Verified ?? false,
                        MatchesPlayed = stats.Count,
                        TotalGoals = stats.Sum(s => s.Goals ?? 0),
                        TotalAssists = stats.Sum(s => s.Assists ?? 0),
                        TotalCards = stats.Sum(s => s.Cards ?? 0),
                        AverageRating = avgRating.HasValue ? Math.Round(avgRating.Value, 1) : null
                    });
                }

                // Squad depth — how many players per position, across the
                // whole roster (not scoped to the match filters above; this
                // is a "do we have cover here" snapshot of the team as it
                // stands today).
                squadDepth = athletes
                    .GroupBy(a => string.IsNullOrWhiteSpace(a.Position) ? "Unspecified" : a.Position!)
                    .Select(g => new CoachReportPositionDepthDto { Position = g.Key, Count = g.Count() })
                    .OrderByDescending(d => d.Count)
                    .ToList();

                // Admin to-do count — athlete-submitted stats still awaiting
                // this coach's verify/reject decision, team-wide (mirrors
                // StatisticsController.GetPendingStatistics's own definition
                // of "pending").
                pendingStatVerifications = await _context.PlayerStatistics
                    .CountAsync(s => !s.Verified && !s.Rejected && s.Athlete!.TeamId == team.TeamId);
            }

            // ---- 3. Recent form — last 5 played results, independent of the
            // report's own date filters, since "current form" means right now ----
            var recentForm = await _context.Matches
                .Where(m => m.CreatedByCoachId == coach.CoachId && m.Result != null)
                .OrderByDescending(m => m.MatchDate)
                .Take(5)
                .Select(m => m.Result!)
                .ToListAsync();

            var recentFormShort = recentForm
                .Select(r => r switch { "Win" => "W", "Loss" => "L", "Draw" => "D", _ => r })
                .ToList();

            // ---- 4. Results broken down by match type, and matches still
            // missing a recorded result ----
            var matchTypeBreakdown = matches
                .Where(m => !string.IsNullOrWhiteSpace(m.MatchType))
                .GroupBy(m => m.MatchType!)
                .Select(g => new CoachReportMatchTypeBreakdownDto
                {
                    MatchType = g.Key,
                    Played = g.Count(m => m.Result is not null),
                    Wins = g.Count(m => m.Result == "Win"),
                    Draws = g.Count(m => m.Result == "Draw"),
                    Losses = g.Count(m => m.Result == "Loss"),
                    GoalsFor = g.Sum(m => m.YourScore ?? 0),
                    GoalsAgainst = g.Sum(m => m.OpponentScore ?? 0)
                })
                .OrderByDescending(b => b.Played)
                .ToList();

            var pendingResults = matches
                .Where(m => m.Result is null)
                .Select(m => new CoachReportMatchEntryDto
                {
                    MatchDate = m.MatchDate,
                    OpponentTeam = m.OpponentTeam,
                    MatchType = m.MatchType,
                    MatchLocation = m.MatchLocation,
                    YourScore = m.YourScore,
                    OpponentScore = m.OpponentScore,
                    Result = m.Result,
                    MatchNotes = m.MatchNotes
                })
                .ToList();

            // ---- 5. Build the readable filter summary shown on the report ----
            var summaryParts = new List<string>();
            if (filter.DateFrom is not null) summaryParts.Add($"From: {filter.DateFrom:dd MMM yyyy}");
            if (filter.DateTo is not null) summaryParts.Add($"To: {filter.DateTo:dd MMM yyyy}");
            if (!string.IsNullOrWhiteSpace(filter.MatchType)) summaryParts.Add($"Type: {filter.MatchType}");
            if (!string.IsNullOrWhiteSpace(filter.Result)) summaryParts.Add($"Result: {filter.Result}");

            var reportData = new CoachReportDataDto
            {
                CoachName = coach.Name ?? "Coach",
                Affiliation = coach.Affiliation,
                TeamName = team?.TeamName,
                GeneratedOn = DateTime.Now,
                FilterSummary = summaryParts.Count > 0 ? string.Join("  |  ", summaryParts) : "All matches, all time",

                MatchesPlayed = matches.Count(m => m.Result is not null),
                Wins = matches.Count(m => m.Result == "Win"),
                Losses = matches.Count(m => m.Result == "Loss"),
                Draws = matches.Count(m => m.Result == "Draw"),
                GoalsScored = matches.Sum(m => m.YourScore ?? 0),
                GoalsConceded = matches.Sum(m => m.OpponentScore ?? 0),

                RecentForm = recentFormShort,
                MatchTypeBreakdown = matchTypeBreakdown,

                MatchHistory = matches.Select(m => new CoachReportMatchEntryDto
                {
                    MatchDate = m.MatchDate,
                    OpponentTeam = m.OpponentTeam,
                    MatchType = m.MatchType,
                    MatchLocation = m.MatchLocation,
                    YourScore = m.YourScore,
                    OpponentScore = m.OpponentScore,
                    Result = m.Result,
                    MatchNotes = m.MatchNotes
                }).ToList(),

                PendingResults = pendingResults,

                Players = players.OrderByDescending(p => p.AverageRating).ToList(),
                DidNotFeature = didNotFeature,
                SquadDepth = squadDepth,
                PendingStatVerifications = pendingStatVerifications
            };

            // ---- 6. Render in the requested format ----
            var fileNameSafeDate = DateTime.Now.ToString("yyyyMMdd_HHmm");

            if ((filter.Format ?? "pdf").Equals("excel", StringComparison.OrdinalIgnoreCase))
            {
                var bytes = _reportService.GenerateCoachExcel(reportData);
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"PrimeScout_CoachReport_{fileNameSafeDate}.xlsx");
            }
            else
            {
                var bytes = _reportService.GenerateCoachPdf(reportData);
                return File(bytes, "application/pdf", $"PrimeScout_CoachReport_{fileNameSafeDate}.pdf");
            }
        }

        //====================================================
        // GET: api/Reports/league
        // Builds a configurable PDF/Excel report for the signed-in League
        // Admin — standings (with per-team form and disciplinary cards),
        // a top-scorers table, recent results, and upcoming fixtures for
        // one of their competitions, filterable by date range.
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpGet("league")]
        public async Task<IActionResult> GenerateLeagueReport([FromQuery] LeagueReportFilterDto filter)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            // ---- 1. Resolve which competition this report is for ----
            League league;
            if (filter.CompetitionId is not null)
            {
                var found = await _context.Leagues
                    .FirstOrDefaultAsync(l => l.LeagueId == filter.CompetitionId && l.LeagueAdminId == admin.LeagueAdminId);
                if (found is null)
                    return NotFound("Competition not found.");
                league = found;
            }
            else
            {
                var myLeagues = await _context.Leagues.Where(l => l.LeagueAdminId == admin.LeagueAdminId).ToListAsync();
                if (myLeagues.Count == 0)
                    return NotFound("You haven't created any competitions yet.");
                if (myLeagues.Count > 1)
                    return BadRequest("You run more than one competition — specify CompetitionId. Options: " +
                        string.Join(", ", myLeagues.Select(l => $"{l.LeagueId}={l.Name}")));
                league = myLeagues[0];
            }

            // ---- 2. Joined teams ----
            var teamIds = await _context.TeamLeagues
                .Where(tl => tl.LeagueId == league.LeagueId)
                .Select(tl => tl.TeamId)
                .ToListAsync();

            var teamNames = await _context.Teams
                .Where(t => teamIds.Contains(t.TeamId))
                .ToDictionaryAsync(t => t.TeamId, t => t.TeamName ?? "Unknown");

            // ---- 3. Fixtures — full season (for "current form") and the
            // date-filtered set (for standings/scorers/results/upcoming) ----
            var allFixtures = await _context.Matches.Where(m => m.LeagueId == league.LeagueId).ToListAsync();

            var fixtures = allFixtures.AsEnumerable();
            if (filter.DateFrom is not null)
                fixtures = fixtures.Where(m => m.MatchDate is not null && m.MatchDate >= filter.DateFrom);
            if (filter.DateTo is not null)
                fixtures = fixtures.Where(m => m.MatchDate is not null && m.MatchDate <= filter.DateTo);
            var filteredFixtures = fixtures.ToList();

            var completedFixtures = filteredFixtures
                .Where(m => m.FixtureStatus == "Completed" && m.HomeScore is not null && m.AwayScore is not null)
                .ToList();

            var allCompletedFixtures = allFixtures
                .Where(m => m.FixtureStatus == "Completed" && m.HomeScore is not null && m.AwayScore is not null)
                .OrderByDescending(m => m.MatchDate)
                .ToList();

            var matchIds = filteredFixtures.Select(m => m.MatchId).ToHashSet();

            // ---- 4. Standings — same points formula as BuildStandingsAsync
            // (3 for a win, 1 for a draw), scoped to the filtered fixtures ----
            var standingsRows = teamIds.ToDictionary(tid => tid, tid => new LeagueReportStandingRowDto
            {
                TeamName = teamNames.TryGetValue(tid, out var n) ? n : "Unknown"
            });

            foreach (var fixture in completedFixtures)
            {
                if (fixture.HomeTeamId is null || fixture.AwayTeamId is null) continue;
                if (!standingsRows.ContainsKey(fixture.HomeTeamId.Value) || !standingsRows.ContainsKey(fixture.AwayTeamId.Value)) continue;

                var home = standingsRows[fixture.HomeTeamId.Value];
                var away = standingsRows[fixture.AwayTeamId.Value];
                int homeScore = fixture.HomeScore!.Value;
                int awayScore = fixture.AwayScore!.Value;

                home.Played++;
                away.Played++;
                home.GoalsFor += homeScore;
                home.GoalsAgainst += awayScore;
                away.GoalsFor += awayScore;
                away.GoalsAgainst += homeScore;

                if (homeScore > awayScore) { home.Won++; home.Points += 3; away.Lost++; }
                else if (homeScore < awayScore) { away.Won++; away.Points += 3; home.Lost++; }
                else { home.Drawn++; away.Drawn++; home.Points += 1; away.Points += 1; }
            }

            foreach (var row in standingsRows.Values)
                row.GoalDifference = row.GoalsFor - row.GoalsAgainst;

            // ---- 5. Form — last 5 results per team, from the FULL season
            // regardless of the date filter, since "current form" is now ----
            foreach (var teamId in teamIds)
            {
                var teamForm = allCompletedFixtures
                    .Where(m => m.HomeTeamId == teamId || m.AwayTeamId == teamId)
                    .Take(5)
                    .Select(m =>
                    {
                        bool isHome = m.HomeTeamId == teamId;
                        int ownScore = isHome ? m.HomeScore!.Value : m.AwayScore!.Value;
                        int otherScore = isHome ? m.AwayScore!.Value : m.HomeScore!.Value;
                        return ownScore > otherScore ? "W" : ownScore < otherScore ? "L" : "D";
                    })
                    .ToList();

                if (standingsRows.TryGetValue(teamId, out var row))
                    row.Form = teamForm;
            }

            // ---- 6. Cards + top scorers — verified stats tied to a match
            // in the filtered fixture set, for athletes on a joined team ----
            var teamStats = await _context.PlayerStatistics
                .Where(s => s.Verified && s.Athlete!.TeamId != null && teamIds.Contains(s.Athlete.TeamId.Value))
                .Select(s => new { s.MatchId, s.AthleteId, s.Goals, s.Assists, s.Cards, TeamId = s.Athlete!.TeamId!.Value })
                .ToListAsync();

            var filteredStats = teamStats
                .Where(s => s.MatchId is not null && s.AthleteId is not null && matchIds.Contains(s.MatchId.Value))
                .ToList();

            var cardsByTeam = filteredStats.GroupBy(s => s.TeamId).ToDictionary(g => g.Key, g => g.Sum(s => s.Cards ?? 0));
            foreach (var (teamId, cards) in cardsByTeam)
            {
                if (standingsRows.TryGetValue(teamId, out var row))
                    row.Cards = cards;
            }

            var topScorerIds = filteredStats
                .GroupBy(s => s.AthleteId!.Value)
                .Select(g => new { AthleteId = g.Key, Goals = g.Sum(s => s.Goals ?? 0), Assists = g.Sum(s => s.Assists ?? 0) })
                .Where(x => x.Goals > 0 || x.Assists > 0)
                .OrderByDescending(x => x.Goals)
                .ThenByDescending(x => x.Assists)
                .Take(10)
                .ToList();

            var scorerAthleteIds = topScorerIds.Select(x => x.AthleteId).ToList();
            var scorerAthletes = await _context.Athletes
                .Where(a => scorerAthleteIds.Contains(a.AthleteId))
                .ToDictionaryAsync(a => a.AthleteId, a => a);

            var topScorers = topScorerIds.Select(x =>
            {
                scorerAthletes.TryGetValue(x.AthleteId, out var athlete);
                var teamName = athlete?.TeamId is not null && teamNames.TryGetValue(athlete.TeamId.Value, out var tn) ? tn : "—";
                return new LeagueReportTopScorerDto
                {
                    Name = athlete?.Name ?? "—",
                    TeamName = teamName,
                    Goals = x.Goals,
                    Assists = x.Assists
                };
            }).ToList();

            // ---- 7. Results + upcoming fixtures ----
            LeagueReportFixtureDto ToFixtureDto(Match m) => new()
            {
                MatchDate = m.MatchDate,
                HomeTeam = m.HomeTeamId is not null && teamNames.TryGetValue(m.HomeTeamId.Value, out var h) ? h : "Unknown",
                AwayTeam = m.AwayTeamId is not null && teamNames.TryGetValue(m.AwayTeamId.Value, out var a) ? a : "Unknown",
                HomeScore = m.HomeScore,
                AwayScore = m.AwayScore,
                FixtureStatus = m.FixtureStatus
            };

            var recentResults = completedFixtures
                .OrderByDescending(m => m.MatchDate)
                .Select(ToFixtureDto)
                .ToList();

            var upcomingFixtures = filteredFixtures
                .Where(m => m.FixtureStatus != "Completed")
                .OrderBy(m => m.MatchDate ?? DateOnly.MaxValue)
                .Select(ToFixtureDto)
                .ToList();

            // ---- 8. Build the readable filter summary shown on the report ----
            var summaryParts = new List<string> { $"Competition: {league.Name}" };
            if (filter.DateFrom is not null) summaryParts.Add($"From: {filter.DateFrom:dd MMM yyyy}");
            if (filter.DateTo is not null) summaryParts.Add($"To: {filter.DateTo:dd MMM yyyy}");

            var reportData = new LeagueReportDataDto
            {
                AdminName = admin.Name ?? "League Admin",
                Organization = admin.Organization,
                CompetitionName = league.Name ?? "Competition",
                Venue = league.Venue,
                StartDate = league.StartDate,
                GeneratedOn = DateTime.Now,
                FilterSummary = string.Join("  |  ", summaryParts),

                TeamsJoined = teamIds.Count,
                TotalFixtures = filteredFixtures.Count,
                CompletedFixtures = completedFixtures.Count,
                UpcomingFixturesCount = upcomingFixtures.Count,

                Standings = standingsRows.Values
                    .OrderByDescending(r => r.Points)
                    .ThenByDescending(r => r.GoalDifference)
                    .ThenByDescending(r => r.GoalsFor)
                    .ToList(),

                TopScorers = topScorers,
                RecentResults = recentResults,
                UpcomingFixtures = upcomingFixtures
            };

            // ---- 9. Render in the requested format ----
            var fileNameSafeDate = DateTime.Now.ToString("yyyyMMdd_HHmm");

            if ((filter.Format ?? "pdf").Equals("excel", StringComparison.OrdinalIgnoreCase))
            {
                var bytes = _reportService.GenerateLeagueExcel(reportData);
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"PrimeScout_LeagueReport_{fileNameSafeDate}.xlsx");
            }
            else
            {
                var bytes = _reportService.GenerateLeaguePdf(reportData);
                return File(bytes, "application/pdf", $"PrimeScout_LeagueReport_{fileNameSafeDate}.pdf");
            }
        }
    }
}