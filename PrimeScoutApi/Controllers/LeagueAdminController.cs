using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    public class LeagueAdminDto
    {
        public int LeagueAdminId { get; set; }
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public string? Organization { get; set; }
    }

    public class UpdateLeagueAdminDto
    {
        public string? Name { get; set; }
        public string? Organization { get; set; }
    }

    // External shape stays "Competition"-named — this is what the
    // frontend already expects. Internally it's backed by League.
    public class CompetitionDto
    {
        public int CompetitionId { get; set; }
        public string? CompetitionName { get; set; }
        public string? StartDate { get; set; } // "YYYY-MM-DD" string over the wire
        public string? Venue { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int TeamsJoinedCount { get; set; }
        public bool ScheduleGenerated { get; set; }
    }

    public class AddCompetitionDto
    {
        public required string CompetitionName { get; set; }
        public string? StartDate { get; set; } // must be "YYYY-MM-DD" if provided
        public string? Venue { get; set; }
    }

    public class JoinedTeamDto
    {
        public int TeamId { get; set; }
        public string? TeamName { get; set; }
        public string? CoachName { get; set; }
        public DateTime DateJoined { get; set; }
    }

    public class FixtureDto
    {
        public int MatchId { get; set; }
        public int CompetitionId { get; set; }
        public int HomeTeamId { get; set; }
        public string? HomeTeamName { get; set; }
        public int AwayTeamId { get; set; }
        public string? AwayTeamName { get; set; }
        public string? MatchDate { get; set; } // "YYYY-MM-DD" string over the wire
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public string? FixtureStatus { get; set; }
    }

    public class SetFixtureResultDto
    {
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
    }

    public class SetFixtureDateDto
    {
        public string? MatchDate { get; set; } // must be "YYYY-MM-DD"
    }

    public class SetStartDateDto
    {
        public required string StartDate { get; set; } // must be "YYYY-MM-DD"
    }

    public class StandingsRowDto
    {
        public int TeamId { get; set; }
        public string? TeamName { get; set; }
        public int Played { get; set; }
        public int Won { get; set; }
        public int Drawn { get; set; }
        public int Lost { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }
        public int GoalDifference { get; set; }
        public int Points { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class LeagueAdminController : ControllerBase
    {
        private readonly PrimeScoutContext _context;

        public LeagueAdminController(PrimeScoutContext context)
        {
            _context = context;
        }

        private async Task<LeagueAdmin?> GetCurrentLeagueAdminAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.LeagueAdmins.FirstOrDefaultAsync(l => l.UserId == userId);
        }

        // "YYYY-MM-DD" string <-> DateOnly, since Match.MatchDate and the new
        // League.StartDate are real DATE columns, not free text.
        private static DateOnly? ParseDateOrNull(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return DateOnly.TryParse(value, out var parsed) ? parsed : null;
        }

        //====================================================
        // GET: api/LeagueAdmin/me
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpGet("me")]
        public async Task<ActionResult<LeagueAdminDto>> GetMe()
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            return Ok(new LeagueAdminDto
            {
                LeagueAdminId = admin.LeagueAdminId,
                UserId = admin.UserId,
                Name = admin.Name,
                Organization = admin.Organization
            });
        }

        //====================================================
        // PUT: api/LeagueAdmin/me
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe(UpdateLeagueAdminDto dto)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            if (!string.IsNullOrWhiteSpace(dto.Name)) admin.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Organization)) admin.Organization = dto.Organization;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // POST: api/LeagueAdmin/CreateCompetition
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpPost("CreateCompetition")]
        public async Task<ActionResult<CompetitionDto>> CreateCompetition(AddCompetitionDto dto)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            if (string.IsNullOrWhiteSpace(dto.CompetitionName))
                return BadRequest("Competition name is required.");

            if (!string.IsNullOrWhiteSpace(dto.StartDate) && ParseDateOrNull(dto.StartDate) is null)
                return BadRequest("Start date must be in YYYY-MM-DD format.");

            var league = new League
            {
                LeagueAdminId = admin.LeagueAdminId,
                Name = dto.CompetitionName.Trim(),
                StartDate = ParseDateOrNull(dto.StartDate),
                Venue = dto.Venue,
                CreatedDate = DateTime.UtcNow
            };

            _context.Leagues.Add(league);
            await _context.SaveChangesAsync();

            return Ok(new CompetitionDto
            {
                CompetitionId = league.LeagueId,
                CompetitionName = league.Name,
                StartDate = league.StartDate?.ToString("yyyy-MM-dd"),
                Venue = league.Venue,
                CreatedDate = league.CreatedDate,
                TeamsJoinedCount = 0,
                ScheduleGenerated = false
            });
        }

        //====================================================
        // PUT: api/LeagueAdmin/competitions/{id}/start-date
        // Sets (or changes) a competition's start date — needed before a
        // schedule can be generated, since the round-robin generator uses
        // it to space out each round's fixture date. Lets an admin who
        // created the competition without one go back and add it.
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpPut("competitions/{id}/start-date")]
        public async Task<ActionResult<CompetitionDto>> SetStartDate(int id, SetStartDateDto dto)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var league = await _context.Leagues
                .FirstOrDefaultAsync(l => l.LeagueId == id && l.LeagueAdminId == admin.LeagueAdminId);

            if (league is null)
                return NotFound("Competition not found.");

            var parsedDate = ParseDateOrNull(dto.StartDate);
            if (parsedDate is null)
                return BadRequest("Start date must be in YYYY-MM-DD format.");

            league.StartDate = parsedDate;
            await _context.SaveChangesAsync();

            var teamsJoinedCount = await _context.TeamLeagues.CountAsync(tl => tl.LeagueId == league.LeagueId);
            var scheduleGenerated = await _context.Matches.AnyAsync(m => m.LeagueId == league.LeagueId);

            return Ok(new CompetitionDto
            {
                CompetitionId = league.LeagueId,
                CompetitionName = league.Name,
                StartDate = league.StartDate?.ToString("yyyy-MM-dd"),
                Venue = league.Venue,
                CreatedDate = league.CreatedDate,
                TeamsJoinedCount = teamsJoinedCount,
                ScheduleGenerated = scheduleGenerated
            });
        }

        //====================================================
        // GET: api/LeagueAdmin/GetMyCompetitions
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpGet("GetMyCompetitions")]
        public async Task<ActionResult<List<CompetitionDto>>> GetMyCompetitions()
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var leagues = await _context.Leagues
                .Where(l => l.LeagueAdminId == admin.LeagueAdminId)
                .OrderByDescending(l => l.CreatedDate)
                .ToListAsync();

            var result = new List<CompetitionDto>();
            foreach (var l in leagues)
            {
                var teamsJoined = await _context.TeamLeagues.CountAsync(tl => tl.LeagueId == l.LeagueId);
                var scheduleExists = await _context.Matches.AnyAsync(m => m.LeagueId == l.LeagueId);

                result.Add(new CompetitionDto
                {
                    CompetitionId = l.LeagueId,
                    CompetitionName = l.Name,
                    StartDate = l.StartDate?.ToString("yyyy-MM-dd"),
                    Venue = l.Venue,
                    CreatedDate = l.CreatedDate,
                    TeamsJoinedCount = teamsJoined,
                    ScheduleGenerated = scheduleExists
                });
            }

            return Ok(result);
        }

        //====================================================
        // GET: api/LeagueAdmin/competitions/{id}/teams
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpGet("competitions/{id}/teams")]
        public async Task<ActionResult<List<JoinedTeamDto>>> GetJoinedTeams(int id)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var league = await _context.Leagues
                .FirstOrDefaultAsync(l => l.LeagueId == id && l.LeagueAdminId == admin.LeagueAdminId);

            if (league is null)
                return NotFound("Competition not found.");

            var joinedTeams = await _context.TeamLeagues
                .Where(tl => tl.LeagueId == id)
                .Join(_context.Teams,
                    tl => tl.TeamId,
                    t => t.TeamId,
                    (tl, t) => new { tl, t })
                .Join(_context.Coaches,
                    x => x.t.CoachId,
                    coach => coach.CoachId,
                    (x, coach) => new JoinedTeamDto
                    {
                        TeamId = x.t.TeamId,
                        TeamName = x.t.TeamName,
                        CoachName = coach.Name,
                        DateJoined = x.tl.DateJoined
                    })
                .ToListAsync();

            return Ok(joinedTeams);
        }

        //====================================================
        // POST: api/LeagueAdmin/competitions/{id}/generate-schedule
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpPost("competitions/{id}/generate-schedule")]
        public async Task<ActionResult<List<FixtureDto>>> GenerateSchedule(int id)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var league = await _context.Leagues
                .FirstOrDefaultAsync(l => l.LeagueId == id && l.LeagueAdminId == admin.LeagueAdminId);

            if (league is null)
                return NotFound("Competition not found.");

            var alreadyGenerated = await _context.Matches.AnyAsync(m => m.LeagueId == id);
            if (alreadyGenerated)
                return BadRequest("A schedule has already been generated for this competition.");

            var teamIds = await _context.TeamLeagues
                .Where(tl => tl.LeagueId == id)
                .Select(tl => tl.TeamId)
                .ToListAsync();

            if (teamIds.Count < 2)
                return BadRequest("At least 2 teams need to join before a schedule can be generated.");

            if (league.StartDate is null)
                return BadRequest("Set a start date for this competition before generating the schedule — it's used to space out the fixture dates.");

            var newFixtures = BuildRoundRobinFixtures(id, teamIds, league.StartDate.Value);

            _context.Matches.AddRange(newFixtures);
            await _context.SaveChangesAsync();

            return Ok(await BuildFixtureDtosAsync(id));
        }

        // Circle-method round robin: fixes team[0] and rotates everyone
        // else around it each round, so every team plays exactly once per
        // round (one "bye" per round if the team count is odd) instead of
        // the naive i-vs-j pairing that never grouped matches into rounds
        // or gave them dates at all. Round 1 lands on the competition's
        // start date, and each following round is one week later.
        private static List<Match> BuildRoundRobinFixtures(int leagueId, List<int> teamIds, DateOnly startDate)
        {
            var rotation = new List<int?>(teamIds.Select(t => (int?)t));
            bool hasBye = rotation.Count % 2 != 0;
            if (hasBye)
                rotation.Add(null); // placeholder so every round has a partner for everyone

            int teamCount = rotation.Count;
            int roundsCount = teamCount - 1;
            var fixtures = new List<Match>();

            for (int round = 0; round < roundsCount; round++)
            {
                var roundDate = startDate.AddDays(round * 7);

                for (int i = 0; i < teamCount / 2; i++)
                {
                    var teamA = rotation[i];
                    var teamB = rotation[teamCount - 1 - i];

                    if (teamA is null || teamB is null)
                        continue; // one of these is the bye slot this round

                    // Alternate home/away across rounds so the same team
                    // isn't always "home" in this pairing.
                    var (homeId, awayId) = round % 2 == 0 ? (teamA.Value, teamB.Value) : (teamB.Value, teamA.Value);

                    fixtures.Add(new Match
                    {
                        LeagueId = leagueId,
                        HomeTeamId = homeId,
                        AwayTeamId = awayId,
                        MatchDate = roundDate,
                        FixtureStatus = "Scheduled",
                        MatchType = "League"
                    });
                }

                // Rotate everyone except the fixed first slot.
                var last = rotation[teamCount - 1];
                for (int i = teamCount - 1; i > 1; i--)
                    rotation[i] = rotation[i - 1];
                rotation[1] = last;
            }

            return fixtures;
        }

        //====================================================
        // GET: api/LeagueAdmin/competitions/{id}/fixtures
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpGet("competitions/{id}/fixtures")]
        public async Task<ActionResult<List<FixtureDto>>> GetFixtures(int id)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var league = await _context.Leagues
                .FirstOrDefaultAsync(l => l.LeagueId == id && l.LeagueAdminId == admin.LeagueAdminId);

            if (league is null)
                return NotFound("Competition not found.");

            return Ok(await BuildFixtureDtosAsync(id));
        }

        //====================================================
        // PUT: api/LeagueAdmin/fixtures/{matchId}/date
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpPut("fixtures/{matchId}/date")]
        public async Task<IActionResult> SetFixtureDate(int matchId, SetFixtureDateDto dto)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var fixture = await GetOwnedFixtureAsync(matchId, admin.LeagueAdminId);
            if (fixture is null)
                return NotFound("Fixture not found.");

            if (!string.IsNullOrWhiteSpace(dto.MatchDate) && ParseDateOrNull(dto.MatchDate) is null)
                return BadRequest("Date must be in YYYY-MM-DD format.");

            fixture.MatchDate = ParseDateOrNull(dto.MatchDate);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // PUT: api/LeagueAdmin/fixtures/{matchId}/result
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpPut("fixtures/{matchId}/result")]
        public async Task<IActionResult> SetFixtureResult(int matchId, SetFixtureResultDto dto)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var fixture = await GetOwnedFixtureAsync(matchId, admin.LeagueAdminId);
            if (fixture is null)
                return NotFound("Fixture not found.");

            fixture.HomeScore = dto.HomeScore;
            fixture.AwayScore = dto.AwayScore;
            fixture.FixtureStatus = "Completed";
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // GET: api/LeagueAdmin/competitions/{id}/standings
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpGet("competitions/{id}/standings")]
        public async Task<ActionResult<List<StandingsRowDto>>> GetStandings(int id)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var league = await _context.Leagues
                .FirstOrDefaultAsync(l => l.LeagueId == id && l.LeagueAdminId == admin.LeagueAdminId);

            if (league is null)
                return NotFound("Competition not found.");

            return Ok(await BuildStandingsAsync(id));
        }

        //====================================================
        // Shared private helpers
        //====================================================
        private async Task<Match?> GetOwnedFixtureAsync(int matchId, int leagueAdminId)
        {
            return await _context.Matches
                .Join(_context.Leagues,
                    m => m.LeagueId,
                    l => l.LeagueId,
                    (m, l) => new { m, l })
                .Where(x => x.m.MatchId == matchId && x.l.LeagueAdminId == leagueAdminId)
                .Select(x => x.m)
                .FirstOrDefaultAsync();
        }

        private async Task<List<FixtureDto>> BuildFixtureDtosAsync(int leagueId)
        {
            var teamNames = await _context.Teams.ToDictionaryAsync(t => t.TeamId, t => t.TeamName);

            var fixtures = await _context.Matches
                .Where(m => m.LeagueId == leagueId)
                .ToListAsync();

            return fixtures.Select(m => new FixtureDto
            {
                MatchId = m.MatchId,
                CompetitionId = leagueId,
                HomeTeamId = m.HomeTeamId ?? 0,
                HomeTeamName = m.HomeTeamId.HasValue && teamNames.ContainsKey(m.HomeTeamId.Value) ? teamNames[m.HomeTeamId.Value] : "Unknown",
                AwayTeamId = m.AwayTeamId ?? 0,
                AwayTeamName = m.AwayTeamId.HasValue && teamNames.ContainsKey(m.AwayTeamId.Value) ? teamNames[m.AwayTeamId.Value] : "Unknown",
                MatchDate = m.MatchDate?.ToString("yyyy-MM-dd"),
                HomeScore = m.HomeScore,
                AwayScore = m.AwayScore,
                FixtureStatus = m.FixtureStatus
            }).ToList();
        }

        private async Task<List<StandingsRowDto>> BuildStandingsAsync(int leagueId)
        {
            var teamIds = await _context.TeamLeagues
                .Where(tl => tl.LeagueId == leagueId)
                .Select(tl => tl.TeamId)
                .ToListAsync();

            var teamNames = await _context.Teams
                .Where(t => teamIds.Contains(t.TeamId))
                .ToDictionaryAsync(t => t.TeamId, t => t.TeamName);

            var completedFixtures = await _context.Matches
                .Where(m => m.LeagueId == leagueId && m.FixtureStatus == "Completed")
                .ToListAsync();

            var rows = teamIds.ToDictionary(tid => tid, tid => new StandingsRowDto
            {
                TeamId = tid,
                TeamName = teamNames.ContainsKey(tid) ? teamNames[tid] : "Unknown"
            });

            foreach (var fixture in completedFixtures)
            {
                if (fixture.HomeTeamId is null || fixture.AwayTeamId is null) continue;
                if (fixture.HomeScore is null || fixture.AwayScore is null) continue;
                if (!rows.ContainsKey(fixture.HomeTeamId.Value) || !rows.ContainsKey(fixture.AwayTeamId.Value)) continue;

                var home = rows[fixture.HomeTeamId.Value];
                var away = rows[fixture.AwayTeamId.Value];

                home.Played++;
                away.Played++;
                home.GoalsFor += fixture.HomeScore.Value;
                home.GoalsAgainst += fixture.AwayScore.Value;
                away.GoalsFor += fixture.AwayScore.Value;
                away.GoalsAgainst += fixture.HomeScore.Value;

                if (fixture.HomeScore.Value > fixture.AwayScore.Value)
                {
                    home.Won++;
                    home.Points += 3;
                    away.Lost++;
                }
                else if (fixture.HomeScore.Value < fixture.AwayScore.Value)
                {
                    away.Won++;
                    away.Points += 3;
                    home.Lost++;
                }
                else
                {
                    home.Drawn++;
                    away.Drawn++;
                    home.Points += 1;
                    away.Points += 1;
                }
            }

            foreach (var row in rows.Values)
            {
                row.GoalDifference = row.GoalsFor - row.GoalsAgainst;
            }

            return rows.Values
                .OrderByDescending(r => r.Points)
                .ThenByDescending(r => r.GoalDifference)
                .ThenByDescending(r => r.GoalsFor)
                .ToList();
        }

        //====================================================
        // DELETE: api/LeagueAdmin/competitions/{id}
        //====================================================
        [Authorize(Roles = "LeagueAdmin")]
        [HttpDelete("competitions/{id}")]
        public async Task<IActionResult> DeleteCompetition(int id)
        {
            var admin = await GetCurrentLeagueAdminAsync();
            if (admin is null)
                return NotFound("League Admin profile not found.");

            var league = await _context.Leagues
                .FirstOrDefaultAsync(l => l.LeagueId == id && l.LeagueAdminId == admin.LeagueAdminId);

            if (league is null)
                return NotFound("Competition not found.");

            _context.Leagues.Remove(league);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}