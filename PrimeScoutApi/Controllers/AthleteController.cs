using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.AthleteDtos;
using PrimeScoutApi.Models.Dtos.AthleteStatisticDtos;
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
    public class AthleteController : ControllerBase
    {
        private readonly PrimeScoutContext _context;

        public AthleteController(PrimeScoutContext context)
        {
            _context = context;
        }

        private async Task<Athlete?> GetCurrentAthleteAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Athletes.FirstOrDefaultAsync(a => a.UserId == userId);
        }

        // PUT: api/Athlete/me
        // Athlete profile management
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> UpdateAthlete(UpdateAthleteDto dto)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (!string.IsNullOrWhiteSpace(dto.Name)) athlete.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Sport)) athlete.Sport = dto.Sport;
            if (!string.IsNullOrWhiteSpace(dto.Position)) athlete.Position = dto.Position;
            if (!string.IsNullOrWhiteSpace(dto.CareerProgression)) athlete.CareerProgression = dto.CareerProgression;
            if (!string.IsNullOrWhiteSpace(dto.ProfilePhoto)) athlete.ProfilePhoto = dto.ProfilePhoto;
            if (!string.IsNullOrWhiteSpace(dto.Region)) athlete.Region = dto.Region;
            if (!string.IsNullOrWhiteSpace(dto.About)) athlete.About = dto.About;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        //====================================================
        // GET: api/Athlete/me
        // Athlete views their own profile
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpGet("GetProfile")]
        public async Task<ActionResult<AthleteDto>> GetAthlete()
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            return Ok(new AthleteDto
            {
                AthleteId = athlete.AthleteId,
                UserId = athlete.UserId,
                Name = athlete.Name,
                DateOfBirth = athlete.DateOfBirth,
                Sport = athlete.Sport,
                Position = athlete.Position,
                CareerProgression = athlete.CareerProgression,
                ProfilePhoto = athlete.ProfilePhoto,
                Verified = athlete.Verified,
                ParentId = athlete.ParentId,
                Region = athlete.Region,
                About = athlete.About,
                Recommended = athlete.Recommended,
            });
        }

        [Authorize]
        [HttpGet("GetAllAthletes")]
        public async Task<ActionResult<List<AthleteDto>>> GetAllAthletes()
        {
            var athletes = await _context.Athletes
                .Select(a => new AthleteDto
                {
                    AthleteId = a.AthleteId,
                    UserId = a.UserId,
                    Name = a.Name,
                    DateOfBirth = a.DateOfBirth,
                    Sport = a.Sport,
                    Position = a.Position,
                    CareerProgression = a.CareerProgression,
                    ProfilePhoto = a.ProfilePhoto,
                    Verified = a.Verified,
                    ParentId = a.ParentId,
                    About = a.About,
                    Recommended = a.Recommended,
                })
                .ToListAsync();

            return Ok(athletes);
        }

        [Authorize]
        [HttpGet("GetAthleteById/{id}")]
        public async Task<ActionResult<AthleteDto>> GetAthleteById(int id)
        {
            var athlete = await _context.Athletes.FirstOrDefaultAsync(a => a.AthleteId == id);
            if (athlete is null)
                return NotFound();

            return Ok(new AthleteDto
            {
                AthleteId = athlete.AthleteId,
                UserId = athlete.UserId,
                Name = athlete.Name,
                DateOfBirth = athlete.DateOfBirth,
                Sport = athlete.Sport,
                Position = athlete.Position,
                CareerProgression = athlete.CareerProgression,
                ProfilePhoto = athlete.ProfilePhoto,
                Verified = athlete.Verified,
                ParentId = athlete.ParentId,
                About = athlete.About,
                Recommended = athlete.Recommended,
            });
        }

        [Authorize(Roles = "Athlete")]
        [HttpPut("me/photo")]
        public async Task<IActionResult> UpdateAthletePhoto(addAthleteProfilePhoto dto)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (string.IsNullOrWhiteSpace(dto.ProfilePhoto))
                return BadRequest("ProfilePhoto is required.");

            athlete.ProfilePhoto = dto.ProfilePhoto;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}