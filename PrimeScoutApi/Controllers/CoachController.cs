using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.AthleteStatisticDtos;
using PrimeScoutApi.Models.Dtos.CoachDtos;
using PrimeScoutApi.Models.Dtos.MatchDto;
using PrimeScoutApi.Models.Dtos.TeamDtos;
using PrimeScoutApi.Services;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachController : ControllerBase
    {
        private readonly PrimeScoutContext _context;
        private readonly NotificationService _notificationService;

        public CoachController(PrimeScoutContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        private async Task<Coach?> GetCurrentCoachAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        //====================================================
        // Calculates live Rating (1.0 base + Win Bonus + Verification Bonus)
        //====================================================
        private async Task<(double Rating, int Played, int Wins, int Losses, int Draws)> CalculateCoachStatsAsync(int coachId)
        {
            var playedMatches = await _context.Matches
                .Where(m => m.CreatedByCoachId == coachId && m.Result != null)
                .ToListAsync();

            int played = playedMatches.Count;
            int wins = playedMatches.Count(m => m.Result == "Win");
            int losses = playedMatches.Count(m => m.Result == "Loss");
            int draws = playedMatches.Count(m => m.Result == "Draw");

            double winBonus = played == 0 ? 0.0 : ((double)wins / played) * 2.0;

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coachId);

            double verificationBonus;
            if (team is null)
            {
                verificationBonus = 2.0;
            }
            else
            {
                var submissions = await _context.PlayerStatistics
                    .Where(s => s.Athlete!.TeamId == team.TeamId)
                    .ToListAsync();

                int total = submissions.Count;
                int verified = submissions.Count(s => s.Verified);

                verificationBonus = total == 0 ? 2.0 : ((double)verified / total) * 2.0;
            }

            double rating = 1.0 + winBonus + verificationBonus;

            return (Math.Round(rating, 1), played, wins, losses, draws);
        }

        //====================================================
        // GET: api/Coach/me
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpGet("GetCoachProfile")]
        public async Task<ActionResult<GetCoachDto>> GetCoach()
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var (rating, played, wins, losses, draws) = await CalculateCoachStatsAsync(coach.CoachId);

            return Ok(new GetCoachDto
            {
                CoachId = coach.CoachId,
                Name = coach.Name,
                Affiliation = coach.Affiliation,
                ProfilePhoto = coach.ProfilePhoto,
                About = coach.About,
                Rating = rating,
                MatchesPlayed = played,
                Wins = wins,
                Losses = losses,
                Draws = draws,
                UserId = coach.UserId,
            });
        }

        //====================================================
        // PUT: api/Coach/me
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpPut("UpdateCoachProfile")]
        public async Task<IActionResult> UpdateCoach(UpdateCoachDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            if (!string.IsNullOrWhiteSpace(dto.Name)) coach.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Affiliation)) coach.Affiliation = dto.Affiliation;
            if (!string.IsNullOrWhiteSpace(dto.About)) coach.About = dto.About;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize]
        [HttpGet("GetCoachById/{id}")]
        public async Task<ActionResult<GetCoachDto>> GetCoachById(int id)
        {
            var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.CoachId == id);
            if (coach is null)
                return NotFound();

            var (rating, played, wins, losses, draws) = await CalculateCoachStatsAsync(coach.CoachId);

            return Ok(new GetCoachDto
            {
                CoachId = coach.CoachId,
                Name = coach.Name,
                Affiliation = coach.Affiliation,
                About = coach.About,
                Rating = rating,
                MatchesPlayed = played,
                Wins = wins,
                Losses = losses,
                Draws = draws,
                UserId = coach.UserId,
            });
        }

        [Authorize]
        [HttpGet("GetAllCoach")]
        public async Task<ActionResult<List<GetCoachDto>>> GetAllCoaches()
        {
            var coaches = await _context.Coaches.ToListAsync();

            var result = new List<GetCoachDto>();
            foreach (var coach in coaches)
            {
                var (rating, played, wins, losses, draws) = await CalculateCoachStatsAsync(coach.CoachId);

                result.Add(new GetCoachDto
                {
                    CoachId = coach.CoachId,
                    Name = coach.Name,
                    Affiliation = coach.Affiliation,
                    About = coach.About,
                    Rating = rating,
                    MatchesPlayed = played,
                    Wins = wins,
                    Losses = losses,
                    Draws = draws,
                    UserId = coach.UserId,
                });
            }

            return Ok(result);
        }

        [Authorize(Roles = "Coach")]
        [HttpPut("me/photo")]
        public async Task<IActionResult> UpdateCoachPhoto(CoachProfilePhotoDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            if (string.IsNullOrWhiteSpace(dto.ProfilePhoto))
                return BadRequest("ProfilePhoto is required.");

            coach.ProfilePhoto = dto.ProfilePhoto;
            await _context.SaveChangesAsync();

            return NoContent();
        }
        //====================================================
        // GET: api/Coach/players
        // Coach's team roster
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpGet("players")]
        public async Task<ActionResult<List<CoachPlayerDto>>> GetPlayers()
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return Ok(new List<CoachPlayerDto>());

            var athletes = await _context.Athletes.Where(a => a.TeamId == team.TeamId).ToListAsync();

            var result = new List<CoachPlayerDto>();
            foreach (var athlete in athletes)
            {
                var ratings = await _context.PlayerStatistics
                    .Where(s => s.AthleteId == athlete.AthleteId && s.Verified && s.MatchRating != null)
                    .Select(s => s.MatchRating!.Value)
                    .ToListAsync();

                result.Add(new CoachPlayerDto
                {
                    AthleteId = athlete.AthleteId,
                    Name = athlete.Name,
                    Position = athlete.Position,
                    ProfilePhoto = athlete.ProfilePhoto,
                    Verified = athlete.Verified,
                    AverageRating = ratings.Count > 0 ? (double)ratings.Average() : null
                });
            }

            return Ok(result);
        }

        public class SendCoachNotificationDto
        {
            public required string Title { get; set; }
            public required string Message { get; set; }
            public required string Target { get; set; } // "AllPlayers", "Parents", "SpecificPlayer"
            public int? AthleteId { get; set; } // required if Target == "SpecificPlayer"
        }

        //====================================================
        // POST: api/Coach/notify
        // Coach broadcasts a notification to their team
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpPost("notify")]
        public async Task<IActionResult> SendNotification(SendCoachNotificationDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return BadRequest("You don't have a team.");

            var athletes = await _context.Athletes.Where(a => a.TeamId == team.TeamId).ToListAsync();

            if (dto.Target == "SpecificPlayer")
            {
                if (dto.AthleteId is null)
                    return BadRequest("AthleteId is required when targeting a specific player.");

                var athlete = athletes.FirstOrDefault(a => a.AthleteId == dto.AthleteId);
                if (athlete?.UserId is not null)
                {
                    await _notificationService.CreateAsync(athlete.UserId.Value, dto.Title, dto.Message, "CoachNotification");
                }
            }
            else if (dto.Target == "Parents")
            {
                var parentIds = athletes.Where(a => a.ParentId != null).Select(a => a.ParentId!.Value).Distinct();
                var parents = await _context.Parents.Where(p => parentIds.Contains(p.ParentId)).ToListAsync();

                foreach (var parent in parents)
                {
                    if (parent.UserId is not null)
                        await _notificationService.CreateAsync(parent.UserId.Value, dto.Title, dto.Message, "CoachNotification");
                }
            }
            else // AllPlayers
            {
                foreach (var athlete in athletes)
                {
                    if (athlete.UserId is not null)
                        await _notificationService.CreateAsync(athlete.UserId.Value, dto.Title, dto.Message, "CoachNotification");
                }
            }

            return Ok();
        }

        //====================================================
// PUT: api/Coach/players/{athleteId}/recommend
// Coach flags a player on their own team as recommended —
// visible to Scouts wherever that athlete's profile is shown.
//====================================================
[Authorize(Roles = "Coach")]
        [HttpPut("players/{athleteId}/recommend")]
        public async Task<IActionResult> RecommendPlayer(int athleteId)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return BadRequest("You don't have a team.");

            var athlete = await _context.Athletes
                .FirstOrDefaultAsync(a => a.AthleteId == athleteId && a.TeamId == team.TeamId);

            if (athlete is null)
                return NotFound("This player is not on your team.");

            athlete.Recommended = true;
            await _context.SaveChangesAsync();

            if (athlete.UserId is not null)
            {
                await _notificationService.CreateAsync(
                    athlete.UserId.Value,
                    "You've Been Recommended!",
                    $"Your coach recommended you to scouts.",
                    "CoachRecommendation",
                    athlete.AthleteId);
            }

            return NoContent();
        }

    }
}