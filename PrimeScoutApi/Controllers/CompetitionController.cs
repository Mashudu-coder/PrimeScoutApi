using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.CompetitionDtos;
using PrimeScoutApi.Models.Dtos.FixtureDtos;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompetitionController : ControllerBase
    {
        private readonly PrimeScoutContext _context;

        public CompetitionController(PrimeScoutContext context)
        {
            _context = context;
        }

        private async Task<Coach?> GetCurrentCoachAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        //====================================================
        // GET: api/Competition
        //====================================================
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<BrowseCompetitionDto>>> GetAllCompetitions()
        {
            var coach = await GetCurrentCoachAsync();
            int? myTeamId = null;

            if (coach is not null)
            {
                var myTeam = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
                myTeamId = myTeam?.TeamId;
            }

            var leagues = await _context.Leagues
                .Where(l => l.LeagueAdminId != null)
                .Join(_context.LeagueAdmins,
                    l => l.LeagueAdminId,
                    la => la.LeagueAdminId,
                    (l, la) => new { l, la })
                .OrderByDescending(x => x.l.CreatedDate)
                .ToListAsync();

            var result = new List<BrowseCompetitionDto>();
            foreach (var x in leagues)
            {
                bool joined = myTeamId is not null &&
                    await _context.TeamLeagues.AnyAsync(tl => tl.LeagueId == x.l.LeagueId && tl.TeamId == myTeamId);

                result.Add(new BrowseCompetitionDto
                {
                    CompetitionId = x.l.LeagueId,
                    CompetitionName = x.l.Name,
                    StartDate = x.l.StartDate?.ToString("yyyy-MM-dd"),
                    Venue = x.l.Venue,
                    LeagueAdminName = x.la.Name,
                    MyTeamJoined = joined
                });
            }

            return Ok(result);
        }

        //====================================================
        // POST: api/Competition/{id}/join
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpPost("{id}/join")]
        public async Task<IActionResult> JoinCompetition(int id)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return BadRequest("You need to create a team before joining a competition.");

            var league = await _context.Leagues.FirstOrDefaultAsync(l => l.LeagueId == id);
            if (league is null)
                return NotFound("Competition not found.");

            bool alreadyJoined = await _context.TeamLeagues
                .AnyAsync(tl => tl.LeagueId == id && tl.TeamId == team.TeamId);

            if (alreadyJoined)
                return BadRequest("Your team has already joined this competition.");

            _context.TeamLeagues.Add(new TeamLeague
            {
                TeamId = team.TeamId,
                LeagueId = id,
                DateJoined = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return Ok();
        }

        //====================================================
        // DELETE: api/Competition/{id}/leave
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpDelete("{id}/leave")]
        public async Task<IActionResult> LeaveCompetition(int id)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return NotFound("You don't have a team.");

            var entry = await _context.TeamLeagues
                .FirstOrDefaultAsync(tl => tl.LeagueId == id && tl.TeamId == team.TeamId);

            if (entry is null)
                return NotFound("Your team has not joined this competition.");

            _context.TeamLeagues.Remove(entry);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // GET: api/Competition/{id}/fixtures
        //====================================================
        [Authorize]
        [HttpGet("{id}/fixtures")]
        public async Task<ActionResult<List<FixtureDto>>> GetFixtures(int id)
        {
            var leagueExists = await _context.Leagues.AnyAsync(l => l.LeagueId == id);
            if (!leagueExists)
                return NotFound("Competition not found.");

            var teamNames = await _context.Teams.ToDictionaryAsync(t => t.TeamId, t => t.TeamName);

            var fixtures = await _context.Matches
                .Where(m => m.LeagueId == id)
                .ToListAsync();

            var result = fixtures.Select(m => new FixtureDto
            {
                MatchId = m.MatchId,
                CompetitionId = id,
                HomeTeamId = m.HomeTeamId ?? 0,
                HomeTeamName = m.HomeTeamId.HasValue && teamNames.ContainsKey(m.HomeTeamId.Value) ? teamNames[m.HomeTeamId.Value] : "Unknown",
                AwayTeamId = m.AwayTeamId ?? 0,
                AwayTeamName = m.AwayTeamId.HasValue && teamNames.ContainsKey(m.AwayTeamId.Value) ? teamNames[m.AwayTeamId.Value] : "Unknown",
                MatchDate = m.MatchDate?.ToString("yyyy-MM-dd"),
                HomeScore = m.HomeScore,
                AwayScore = m.AwayScore,
                FixtureStatus = m.FixtureStatus
            }).ToList();

            return Ok(result);
        }

        //====================================================
        // GET: api/Competition/{id}/standings
        //====================================================
        [Authorize]
        [HttpGet("{id}/standings")]
        public async Task<ActionResult<List<StandingRowsDto>>> GetStandings(int id)
        {
            var leagueExists = await _context.Leagues.AnyAsync(l => l.LeagueId == id);
            if (!leagueExists)
                return NotFound("Competition not found.");

            var teamIds = await _context.TeamLeagues
                .Where(tl => tl.LeagueId == id)
                .Select(tl => tl.TeamId)
                .ToListAsync();

            var teamNames = await _context.Teams
                .Where(t => teamIds.Contains(t.TeamId))
                .ToDictionaryAsync(t => t.TeamId, t => t.TeamName);

            var completedFixtures = await _context.Matches
                .Where(m => m.LeagueId == id && m.FixtureStatus == "Completed")
                .ToListAsync();

            var rows = teamIds.ToDictionary(tid => tid, tid => new StandingRowsDto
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

            var ranked = rows.Values
                .OrderByDescending(r => r.Points)
                .ThenByDescending(r => r.GoalDifference)
                .ThenByDescending(r => r.GoalsFor)
                .ToList();

            return Ok(ranked);
        }
    }
}
