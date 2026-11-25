// File location in the project: Controllers/TeamController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.TeamDtos;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly PrimeScoutContext _context;

        public TeamController(PrimeScoutContext context)
        {
            _context = context;
        }

        private async Task<string> GenerateUniqueInviteCodeAsync()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no O/0/I/1 to avoid confusion
            var random = new Random();

            string code;
            bool exists;

            do
            {
                code = new string(Enumerable.Range(0, 6)
                    .Select(_ => chars[random.Next(chars.Length)])
                    .ToArray());

                exists = await _context.Teams.AnyAsync(t => t.InviteCode == code);
            }
            while (exists);

            return code;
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

        //====================================================
        // POST: api/Coach/team
        // Coach creates their Team (one per Coach)
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpPost("AddTeam")]
        public async Task<ActionResult<GetTeamDto>> CreateTeam(AddTeamDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            bool alreadyHasTeam = await _context.Teams.AnyAsync(t => t.CoachId == coach.CoachId);
            if (alreadyHasTeam)
                return BadRequest("You already have a team.");

            var inviteCode = await GenerateUniqueInviteCodeAsync();

            var team = new Team
            {
                CoachId = coach.CoachId,
                TeamName = dto.TeamName,
                InviteCode = inviteCode
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return Ok(new GetTeamDto
            {
                TeamId = team.TeamId,
                CoachId = team.CoachId,
                TeamName = team.TeamName,
                InviteCode = team.InviteCode
            });
        }

        //====================================================
        // GET: api/Coach/team
        // Coach views their own Team
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpGet("GetCoachTeam")]
        public async Task<ActionResult<GetTeamDto>> GetMyTeam()
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.CoachId == coach.CoachId);
            if (team is null)
                return NotFound("You don't have a team yet.");

            return Ok(new GetTeamDto
            {
                TeamId = team.TeamId,
                CoachId = team.CoachId,
                TeamName = team.TeamName,
                InviteCode = team.InviteCode
            });
        }

        //====================================================
        // POST: api/Athlete/team/join
        // Athlete joins a Coach's Team using an invite code
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpPost("JoinTeam")]
        public async Task<ActionResult<GetTeamDto>> JoinTeam(JoinTeamDto dto)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (athlete.TeamId is not null)
                return BadRequest("You are already on a team. Leave your current team before joining another.");

            if (string.IsNullOrWhiteSpace(dto.InviteCode))
                return BadRequest("Invite code is required.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.InviteCode == dto.InviteCode);
            if (team is null)
                return BadRequest("Invalid invite code.");

            athlete.TeamId = team.TeamId;
            await _context.SaveChangesAsync();

            return Ok(new GetTeamDto
            {
                TeamId = team.TeamId,
                CoachId = team.CoachId,
                TeamName = team.TeamName,
                InviteCode = team.InviteCode
            });
        }

        //====================================================
        // DELETE: api/Team/LeaveTeam
        // Athlete leaves their current Team. Clears Athlete.TeamId only —
        // the athlete's profile, stats and match history are untouched,
        // so nothing is lost if they rejoin (this team or another) later.
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpDelete("LeaveTeam")]
        public async Task<IActionResult> LeaveTeam()
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (athlete.TeamId is null)
                return BadRequest("You are not currently on a team.");

            athlete.TeamId = null;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //====================================================
        // GET: api/Athlete/team
        // Athlete views their own Team
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpGet("GetAthleteteam")]
        public async Task<ActionResult<GetTeamDto>> GetAthleteTeam()
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (athlete.TeamId is null)
                return NotFound("You are not on a team yet.");

            var team = await _context.Teams.FirstOrDefaultAsync(t => t.TeamId == athlete.TeamId);
            if (team is null)
                return NotFound("Team not found.");

            return Ok(new GetTeamDto
            {
                TeamId = team.TeamId,
                CoachId = team.CoachId,
                TeamName = team.TeamName,
                InviteCode = team.InviteCode
            });
        }

        //====================================================
        // GET: api/Team/GetMySquad
        // Athlete views their teammates (everyone on the same Team,
        // including themselves — MyTeamScreen marks "YOU" by athleteId).
        //
        // NOTE: this endpoint was missing from TeamController entirely,
        // which is why MyTeamScreen's Promise.all always failed with a
        // 404 on this call and the whole screen showed "failed to fetch
        // team" — even for athletes who DO have a team.
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpGet("GetMySquad")]
        public async Task<ActionResult<List<SquadMemberDto>>> GetMySquad()
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (athlete.TeamId is null)
                return Ok(new List<SquadMemberDto>()); // no team yet -> empty list, not an error

            var squad = await _context.Athletes
                .Where(a => a.TeamId == athlete.TeamId)
                .OrderBy(a => a.Name)
                .Select(a => new SquadMemberDto
                {
                    AthleteId = a.AthleteId,
                    Name = a.Name,
                    Position = a.Position,
                    ProfilePhoto = a.ProfilePhoto,
                    JerseyNumber = a.JerseyNumber,
                    Verified = a.Verified
                })
                .ToListAsync();

            return Ok(squad);
        }
    }
}