using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.AthleteStatisticDtos;
using PrimeScoutApi.Services;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly PrimeScoutContext _context;
        private readonly NotificationService _notificationService;

        public StatisticsController(PrimeScoutContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        private async Task<Athlete?> GetCurrentAthleteAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Athletes.FirstOrDefaultAsync(a => a.UserId == userId);
        }


        private async Task<Coach?> GetCurrentCoachAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        //====================================================
        // POST: api/Athlete/me/statistics
        // UC002 — Athlete submits performance stats for a match (pending Coach verification)
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpPost("AddStats")]
        public async Task<ActionResult<GetStatisticDto>> AddPlayerStatistic(AddPlayerStatisticDto dto)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            var match = await _context.Matches.FirstOrDefaultAsync(m => m.MatchId == dto.MatchId);
            if (match is null)
                return BadRequest("The specified match does not exist.");

            // Ensure the match actually belongs to the athlete's team's coach
            if (athlete.TeamId is null)
                return BadRequest("You must be on a team to submit statistics.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.TeamId == athlete.TeamId);
            if (team is null || match.CreatedByCoachId != team.CoachId)
                return BadRequest("You can only submit statistics for matches created by your team's coach.");

            bool playerMatchExists = await _context.PlayerMatches
                .AnyAsync(pm => pm.AthleteId == athlete.AthleteId && pm.MatchId == dto.MatchId);

            if (!playerMatchExists)
            {
                _context.PlayerMatches.Add(new PlayerMatch
                {
                    AthleteId = athlete.AthleteId,
                    MatchId = dto.MatchId
                });
            }

            var stat = new PlayerStatistic
            {
                AthleteId = athlete.AthleteId,
                MatchId = dto.MatchId,
                Goals = dto.Goals,
                Assists = dto.Assists,
                MinutesPlayed = dto.MinutesPlayed,
                MatchRating = dto.MatchRating,
                Cards = dto.Cards,
                Verified = false,
                Rejected = false
            };

            _context.PlayerStatistics.Add(stat);
            await _context.SaveChangesAsync();

            return Ok(new GetStatisticDto
            {
                StatId = stat.StatId,
                AthleteId = stat.AthleteId,
                MatchId = stat.MatchId,
                Goals = stat.Goals,
                Assists = stat.Assists,
                MinutesPlayed = stat.MinutesPlayed,
                MatchRating = stat.MatchRating,
                Cards = stat.Cards,
                Verified = stat.Verified,
                Rejected = stat.Rejected,
                MatchDate = match.MatchDate,
                OpponentTeam = match.OpponentTeam,
                MatchType = match.MatchType
            });
        }

        //====================================================
        // GET: api/Athlete/me/statistics
        // Athlete sees ALL their own stats — pending, verified, and rejected
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpGet("GetMyStats")]
        public async Task<ActionResult<List<GetStatisticDto>>> GetMyStatistics()
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            var stats = await _context.PlayerStatistics
                .Where(s => s.AthleteId == athlete.AthleteId)
                .Select(s => new GetStatisticDto
                {
                    StatId = s.StatId,
                    AthleteId = s.AthleteId,
                    MatchId = s.MatchId,
                    Goals = s.Goals,
                    Assists = s.Assists,
                    MinutesPlayed = s.MinutesPlayed,
                    MatchRating = s.MatchRating,
                    Cards = s.Cards,
                    Verified = s.Verified,
                    Rejected = s.Rejected,
                    MatchDate = s.Match!.MatchDate,
                    OpponentTeam = s.Match!.OpponentTeam,
                    MatchType = s.Match!.MatchType
                })
                .OrderByDescending(s => s.MatchDate)
                .ToListAsync();

            return Ok(stats);
        }

        //====================================================
        // GET: api/Coach/statistics/pending
        // Coach views stats submitted by their team's athletes that are
        // still awaiting a decision — explicitly excludes rejected ones,
        // otherwise a rejected stat would keep reappearing here forever
        // since "not yet verified" and "rejected" would look identical.
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpGet("GetAthleteStats/pending")]
        public async Task<ActionResult<List<GetStatisticDto>>> GetPendingStatistics()
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return Ok(new List<GetStatisticDto>()); // no team yet -> nothing to show

            var pendingStats = await _context.PlayerStatistics
                .Where(s => !s.Verified && !s.Rejected && s.Athlete!.TeamId == team.TeamId)
                .Select(s => new GetStatisticDto
                {
                    StatId = s.StatId,
                    AthleteId = s.AthleteId,
                    MatchId = s.MatchId,
                    Goals = s.Goals,
                    Assists = s.Assists,
                    MinutesPlayed = s.MinutesPlayed,
                    MatchRating = s.MatchRating,
                    Cards = s.Cards,
                    Verified = s.Verified,
                    Rejected = s.Rejected,
                    MatchDate = s.Match!.MatchDate,
                    OpponentTeam = s.Match!.OpponentTeam,
                    MatchType = s.Match!.MatchType
                })
                .OrderByDescending(s => s.MatchDate)
                .ToListAsync();

            return Ok(pendingStats);
        }

        //====================================================
        // PUT: api/Coach/VerifyAthleteStats/{id}
        // Handles BOTH accept and reject through the same dto.Verified
        // flag — same pattern already used for media verification.
        // dto.Verified == true  -> accepted, counts as real verified stats
        // dto.Verified == false -> rejected, permanently excluded from
        //                          the pending list (won't reappear)
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpPut("VerifyAthleteStats/{id}")]
        public async Task<IActionResult> VerifyStatistic(int id, VerifyStatisticDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return BadRequest("You don't have a team.");

            var stat = await _context.PlayerStatistics
                .Include(s => s.Athlete)
                .FirstOrDefaultAsync(s => s.StatId == id);

            if (stat is null)
                return NotFound("Statistic not found.");

            if (stat.Athlete?.TeamId != team.TeamId)
                return Forbid("You can only verify statistics from athletes on your own team.");

            stat.Verified = dto.Verified;
            stat.Rejected = !dto.Verified;
            await _context.SaveChangesAsync();

            if (stat.Athlete?.UserId is not null)
            {
                await _notificationService.CreateAsync(
                    stat.Athlete.UserId.Value,
                    dto.Verified ? "Stats Verified" : "Stats Rejected",
                    dto.Verified
                        ? "Your match statistics have been verified by your coach."
                        : "Your match statistics were not approved by your coach.",
                    "StatsVerification",
                    stat.StatId);
            }

            return NoContent();
        }

        //====================================================
        // GET: api/Statistics/GetAthleteStats/{athleteId}
        // Public view — only verified stats are shown
        //====================================================
        [Authorize]
        [HttpGet("GetAthleteStats/{athleteId}")]
        public async Task<ActionResult<List<GetStatisticDto>>> GetAthleteStatsPublic(int athleteId)
        {
            var stats = await _context.PlayerStatistics
                .Where(s => s.AthleteId == athleteId && s.Verified)
                .Join(_context.Matches,
                    s => s.MatchId,
                    m => m.MatchId,
                    (s, m) => new GetStatisticDto
                    {
                        StatId = s.StatId,
                        AthleteId = s.AthleteId,
                        MatchId = s.MatchId,
                        Goals = s.Goals,
                        Assists = s.Assists,
                        MinutesPlayed = s.MinutesPlayed,
                        MatchRating = s.MatchRating,
                        Verified = s.Verified,
                        Rejected = s.Rejected,
                        MatchDate = m.MatchDate,
                        OpponentTeam = m.OpponentTeam,
                        MatchType = m.MatchType
                    })
                .OrderByDescending(s => s.MatchDate)
                .ToListAsync();

            return Ok(stats);
        }



    }
}