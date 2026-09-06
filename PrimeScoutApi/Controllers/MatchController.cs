using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.MatchDto;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchController : ControllerBase
    {
        private readonly PrimeScoutContext _context;

        public MatchController(PrimeScoutContext context)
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

        private async Task<Athlete?> GetCurrentAthleteAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Athletes.FirstOrDefaultAsync(a => a.UserId == userId);
        }


        private static readonly string[] ValidMatchTypes = { "League", "Cup", "Friendly", "Tournament" };

        [Authorize(Roles = "Coach")]
        [HttpPost("CreateMatche")]
        public async Task<ActionResult<GetMatchDto>> CreateMatch(AddMatchDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            bool hasTeam = await _context.Teams.AnyAsync(t => t.CoachId == coach.CoachId);
            if (!hasTeam)
                return BadRequest("You need to create a team before adding matches.");

            if (string.IsNullOrWhiteSpace(dto.OpponentTeam))
                return BadRequest("Opponent team is required.");

            if (!ValidMatchTypes.Contains(dto.MatchType))
                return BadRequest($"Match type must be one of: {string.Join(", ", ValidMatchTypes)}.");

            var match = new Match
            {
                MatchDate = dto.MatchDate,
                OpponentTeam = dto.OpponentTeam,
                MatchType = dto.MatchType,
                MatchLocation = dto.MatchLocation,
                CreatedByCoachId = coach.CoachId,
                VerifiedStatus = false
            };

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            return Ok(new GetMatchDto
            {
                MatchId = match.MatchId,
                MatchDate = match.MatchDate,
                MatchLocation = match.MatchLocation,
                OpponentTeam = match.OpponentTeam,
                MatchType = match.MatchType,
                VerifiedStatus = match.VerifiedStatus,
                CreatedByCoachId = match.CreatedByCoachId,
                YourScore = match.YourScore,
                OpponentScore = match.OpponentScore,
                Result = match.Result,
                MatchNotes = match.MatchNotes


            });
        }

        //====================================================
        // GET: api/Coach/matches
        // Coach views all matches they've created
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpGet("GetCoachmatches")]
        public async Task<ActionResult<List<GetMatchDto>>> GetMyMatches()
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var matches = await _context.Matches
                .Where(m => m.CreatedByCoachId == coach.CoachId)
                .Select(m => new GetMatchDto
                {
                    MatchId = m.MatchId,
                    MatchDate = m.MatchDate,
                    MatchLocation = m.MatchLocation,
                    OpponentTeam = m.OpponentTeam,
                    MatchType = m.MatchType,
                    VerifiedStatus = m.VerifiedStatus,
                    CreatedByCoachId = m.CreatedByCoachId,
                    YourScore = m.YourScore,
                    OpponentScore = m.OpponentScore,
                    Result = m.Result,
                    MatchNotes = m.MatchNotes
                })
                .ToListAsync();

            return Ok(matches);
        }


        //====================================================
        // GET: api/Athlete/matches
        // Matches available for the Athlete to select when submitting stats
        // (scoped to matches created by their Team's Coach)
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpGet("GetAthleteTeamMatches")]
        public async Task<ActionResult<List<GetMatchDto>>> GetAvailableMatches()
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (athlete.TeamId is null)
                return Ok(new List<GetMatchDto>()); // no team yet -> empty list, not an error

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.TeamId == athlete.TeamId);
            if (team is null)
                return Ok(new List<GetMatchDto>());

            var matches = await _context.Matches
                .Where(m => m.CreatedByCoachId == team.CoachId)
                .OrderByDescending(m => m.MatchDate)
                .Select(m => new GetMatchDto
                {
                    MatchId = m.MatchId,
                    MatchDate = m.MatchDate,
                    MatchLocation = m.MatchLocation,
                    OpponentTeam = m.OpponentTeam,
                    MatchType = m.MatchType,
                    VerifiedStatus = m.VerifiedStatus,
                    CreatedByCoachId = m.CreatedByCoachId,
                    YourScore = m.YourScore,
                    OpponentScore = m.OpponentScore,
                    Result = m.Result,
                    MatchNotes = m.MatchNotes
                })
                .ToListAsync();

            return Ok(matches);
        }

        //====================================================
        // PUT: api/Match/{id}/result
        // Coach uploads/updates the result of a match they created
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpPut("{id}/UpdateMatchResult")]
        public async Task<ActionResult<GetMatchDto>> AddMatchResult(int id, UpdateMatchDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var match = await _context.Matches.FirstOrDefaultAsync(m => m.MatchId == id);
            if (match is null)
                return NotFound("Match not found.");

            if (match.CreatedByCoachId != coach.CoachId)
                return Forbid("You can only add results to matches you created.");

            match.YourScore = dto.YourScore;
            match.OpponentScore = dto.OpponentScore;
            match.MatchNotes = dto.MatchNotes;

            match.Result = dto.YourScore > dto.OpponentScore ? "Win"
                         : dto.YourScore < dto.OpponentScore ? "Loss"
                         : "Draw";

            await _context.SaveChangesAsync();

            return Ok(new GetMatchDto
            {
                MatchId = match.MatchId,
                MatchDate = match.MatchDate,
                MatchLocation = match.MatchLocation,
                OpponentTeam = match.OpponentTeam,
                MatchType = match.MatchType,
                VerifiedStatus = match.VerifiedStatus,
                CreatedByCoachId = match.CreatedByCoachId,
                YourScore = match.YourScore,
                OpponentScore = match.OpponentScore,
                Result = match.Result,
                MatchNotes = match.MatchNotes
            });
        }
    }
}
