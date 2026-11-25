using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos;
using PrimeScoutApi.Models.Dtos.ScoutDtos;
using PrimeScoutApi.Services;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScoutController : ControllerBase
    {
        // Add NotificationService to the constructor if not already there:
        private readonly PrimeScoutContext _context;
        private readonly NotificationService _notificationService;

        public ScoutController(PrimeScoutContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }
        private async Task<Scout?> GetCurrentScoutAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Scouts.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        private static ScoutDto ToDto(Scout scout) => new()
        {
            ScoutId = scout.ScoutId,
            UserId = scout.UserId,
            Name = scout.Name,
            Organization = scout.Organization,
            SportFocus = scout.SportFocus,
            ContactInfo = scout.ContactInfo,
            ProfilePhoto = scout.ProfilePhoto,
            About = scout.About
        };

        private static int CalculateAge(DateOnly dob)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;
            return age;
        }

        //====================================================
        // GET: api/Scout/me
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("me")]
        public async Task<ActionResult<ScoutDto>> GetScout()
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            return Ok(ToDto(scout));
        }

        //====================================================
        // PUT: api/Scout/me
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateScout(UpdateScoutDto dto)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            if (!string.IsNullOrWhiteSpace(dto.Name)) scout.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Organization)) scout.Organization = dto.Organization;
            if (!string.IsNullOrWhiteSpace(dto.SportFocus)) scout.SportFocus = dto.SportFocus;
            if (!string.IsNullOrWhiteSpace(dto.ContactInfo)) scout.ContactInfo = dto.ContactInfo;
            if (!string.IsNullOrWhiteSpace(dto.About)) scout.About = dto.About;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // PUT: api/Scout/me/photo
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpPut("me/photo")]
        public async Task<IActionResult> UpdateScoutPhoto(UpdateScoutPhotoDto dto)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            if (string.IsNullOrWhiteSpace(dto.ProfilePhoto))
                return BadRequest("ProfilePhoto is required.");

            scout.ProfilePhoto = dto.ProfilePhoto;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // GET: api/Scout/dashboard
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("dashboard")]
        public async Task<ActionResult<ScoutDashboardDto>> GetDashboard()
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            int scoutedCount = await _context.ScoutViews
                .Where(v => v.ScoutId == scout.ScoutId)
                .Select(v => v.AthleteId)
                .Distinct()
                .CountAsync();

            int favoritesCount = await _context.ScoutFavorites
                .CountAsync(f => f.ScoutId == scout.ScoutId);

            int recruitedCount = await _context.RecruitmentOffers
                .CountAsync(o => o.ScoutId == scout.ScoutId && o.Status == "Accepted");

            return Ok(new ScoutDashboardDto
            {
                ScoutedCount = scoutedCount,
                FavoritesCount = favoritesCount,
                RecruitedCount = recruitedCount
            });
        }

        //====================================================
        // GET: api/Scout/discover
        // Athlete search/filter for the Discover page
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("discover")]
        public async Task<ActionResult<List<DiscoverAthleteDto>>> Discover([FromQuery] DiscoverFilterDto filter)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var query = _context.Athletes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Sport))
                query = query.Where(a => a.Sport == filter.Sport);

            if (!string.IsNullOrWhiteSpace(filter.Position))
                query = query.Where(a => a.Position != null && a.Position.Contains(filter.Position));

            if (!string.IsNullOrWhiteSpace(filter.Region))
                query = query.Where(a => a.Region != null && a.Region.Contains(filter.Region));

            var athletes = await query.ToListAsync();

            var myFavoriteIds = await _context.ScoutFavorites
                .Where(f => f.ScoutId == scout.ScoutId)
                .Select(f => f.AthleteId)
                .ToListAsync();

            var results = new List<DiscoverAthleteDto>();

            foreach (var athlete in athletes)
            {
                if (filter.MinAge is not null || filter.MaxAge is not null)
                {
                    if (athlete.DateOfBirth is null) continue;
                    int age = CalculateAge(athlete.DateOfBirth.Value);
                    if (filter.MinAge is not null && age < filter.MinAge) continue;
                    if (filter.MaxAge is not null && age > filter.MaxAge) continue;
                }

                var verifiedRatings = await _context.PlayerStatistics
                    .Where(s => s.AthleteId == athlete.AthleteId && s.Verified && s.MatchRating != null)
                    .Select(s => s.MatchRating!.Value)
                    .ToListAsync();

                double? avgRating = verifiedRatings.Count > 0 ? (double)verifiedRatings.Average() : null;

                if (filter.MinimumRating is not null && (avgRating is null || avgRating < filter.MinimumRating))
                    continue;

                results.Add(new DiscoverAthleteDto
                {
                    AthleteId = athlete.AthleteId,
                    Name = athlete.Name,
                    Sport = athlete.Sport,
                    Position = athlete.Position,
                    Region = athlete.Region,
                    ProfilePhoto = athlete.ProfilePhoto,
                    Verified = athlete.Verified,
                    AverageRating = avgRating.HasValue ? Math.Round(avgRating.Value, 1) : null,
                    TopRated = avgRating.HasValue && avgRating.Value >= 8.5,
                    IsFavorited = myFavoriteIds.Contains(athlete.AthleteId)
                });
            }

            return Ok(results.OrderByDescending(r => r.AverageRating).ToList());
        }

        //====================================================
        // POST: api/Scout/view/{athleteId}
        // Records that this Scout viewed this athlete's profile
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpPost("view/{athleteId}")]
        public async Task<IActionResult> RecordView(int athleteId)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            bool athleteExists = await _context.Athletes.AnyAsync(a => a.AthleteId == athleteId);
            if (!athleteExists)
                return NotFound("Athlete not found.");

            _context.ScoutViews.Add(new ScoutView
            {
                ScoutId = scout.ScoutId,
                AthleteId = athleteId,
                ViewedDate = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // POST: api/Scout/favorites/{athleteId}
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpPost("favorites/{athleteId}")]
        public async Task<IActionResult> AddFavorite(int athleteId)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            bool athleteExists = await _context.Athletes.AnyAsync(a => a.AthleteId == athleteId);
            if (!athleteExists)
                return NotFound("Athlete not found.");

            bool alreadyFavorited = await _context.ScoutFavorites
                .AnyAsync(f => f.ScoutId == scout.ScoutId && f.AthleteId == athleteId);
            if (alreadyFavorited)
                return BadRequest("Athlete is already in your favorites.");

            _context.ScoutFavorites.Add(new ScoutFavorite
            {
                ScoutId = scout.ScoutId,
                AthleteId = athleteId,
                FavoritedDate = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // DELETE: api/Scout/favorites/{athleteId}
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpDelete("favorites/{athleteId}")]
        public async Task<IActionResult> RemoveFavorite(int athleteId)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var favorite = await _context.ScoutFavorites
                .FirstOrDefaultAsync(f => f.ScoutId == scout.ScoutId && f.AthleteId == athleteId);
            if (favorite is null)
                return NotFound("This athlete is not in your favorites.");

            _context.ScoutFavorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // GET: api/Scout/favorites
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("favorites")]
        public async Task<ActionResult<List<DiscoverAthleteDto>>> GetFavorites()
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var favoriteAthleteIds = await _context.ScoutFavorites
                .Where(f => f.ScoutId == scout.ScoutId)
                .Select(f => f.AthleteId)
                .ToListAsync();

            var athletes = await _context.Athletes
                .Where(a => favoriteAthleteIds.Contains(a.AthleteId))
                .ToListAsync();

            var results = new List<DiscoverAthleteDto>();
            foreach (var athlete in athletes)
            {
                var verifiedRatings = await _context.PlayerStatistics
                    .Where(s => s.AthleteId == athlete.AthleteId && s.Verified && s.MatchRating != null)
                    .Select(s => s.MatchRating!.Value)
                    .ToListAsync();

                double? avgRating = verifiedRatings.Count > 0 ? (double)verifiedRatings.Average() : null;

                results.Add(new DiscoverAthleteDto
                {
                    AthleteId = athlete.AthleteId,
                    Name = athlete.Name,
                    Sport = athlete.Sport,
                    Position = athlete.Position,
                    Region = athlete.Region,
                    ProfilePhoto = athlete.ProfilePhoto,
                    Verified = athlete.Verified,
                    AverageRating = avgRating.HasValue ? Math.Round(avgRating.Value, 1) : null,
                    TopRated = avgRating.HasValue && avgRating.Value >= 8.5,
                    IsFavorited = true
                });
            }

            return Ok(results);
        }

        //====================================================
        // GET: api/Scout
        //====================================================
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<ScoutDto>>> GetAllScouts()
        {
            var scouts = await _context.Scouts.ToListAsync();
            return Ok(scouts.Select(ToDto).ToList());
        }

        //====================================================
        // GET: api/Scout/{id}
        //====================================================
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ScoutDto>> GetScoutById(int id)
        {
            var scout = await _context.Scouts.FirstOrDefaultAsync(s => s.ScoutId == id);
            if (scout is null)
                return NotFound();

            return Ok(ToDto(scout));
        }
        //====================================================
        // POST: api/Scout/offers/{athleteId}
        // Scout sends a recruitment offer — auto-flags parental consent if the athlete is a minor
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpPost("offers/{athleteId}")]
        public async Task<IActionResult> SendOffer(int athleteId, SendOfferDto dto)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var athlete = await _context.Athletes.FirstOrDefaultAsync(a => a.AthleteId == athleteId);
            if (athlete is null)
                return NotFound("Athlete not found.");

            bool requiresConsent = athlete.DateOfBirth is not null && CalculateAge(athlete.DateOfBirth.Value) < 18;

            var offer = new RecruitmentOffer
            {
                ScoutId = scout.ScoutId,
                AthleteId = athleteId,
                Title = dto.Title,
                EventDate = dto.EventDate,
                Location = dto.Location,
                AttachmentUrl = dto.AttachmentUrl,
                Status = "Pending",
                RequiresParentConsent = requiresConsent,
                ParentApproved = requiresConsent ? (bool?)null : true,
                DateSent = DateTime.UtcNow
            };

            _context.RecruitmentOffers.Add(offer);
            await _context.SaveChangesAsync();

            if (athlete.UserId is not null)
            {
                await _notificationService.CreateAsync(
                    athlete.UserId.Value,
                    "New Offer!",
                    $"{scout.Name} just sent you a recruitment offer. Tap to view details.",
                    "RecruitmentOffer",
                    offer.OfferId);
            }

            return Ok();
        }

        //====================================================
        // GET: api/Scout/watchlist
        // The current scout's full shortlist, with any tags assigned
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("watchlist")]
        public async Task<ActionResult<List<WatchlistEntryDto>>> GetWatchlist()
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var entries = await _context.ScoutWatchlists
                .Include(w => w.Athlete)
                .Where(w => w.ScoutId == scout.ScoutId)
                .OrderByDescending(w => w.DateAdded)
                .Select(w => new WatchlistEntryDto
                {
                    AthleteId = w.AthleteId,
                    AthleteName = w.Athlete!.Name,
                    AthleteProfilePhoto = w.Athlete.ProfilePhoto,
                    Position = w.Athlete.Position,
                    Tag = w.Tag,
                    DateAdded = w.DateAdded
                })
                .ToListAsync();

            return Ok(entries);
        }

        //====================================================
        // POST: api/Scout/watchlist/{athleteId}
        // Adds an athlete to the scout's shortlist
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpPost("watchlist/{athleteId}")]
        public async Task<IActionResult> AddToWatchlist(int athleteId)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            bool athleteExists = await _context.Athletes.AnyAsync(a => a.AthleteId == athleteId);
            if (!athleteExists)
                return NotFound("Athlete not found.");

            bool alreadyShortlisted = await _context.ScoutWatchlists
                .AnyAsync(w => w.ScoutId == scout.ScoutId && w.AthleteId == athleteId);
            if (alreadyShortlisted)
                return NoContent(); // already there — treat as success, no duplicate error needed

            _context.ScoutWatchlists.Add(new ScoutWatchlist
            {
                ScoutId = scout.ScoutId,
                AthleteId = athleteId,
                DateAdded = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // DELETE: api/Scout/watchlist/{athleteId}
        // Removes an athlete from the scout's shortlist
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpDelete("watchlist/{athleteId}")]
        public async Task<IActionResult> RemoveFromWatchlist(int athleteId)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var entry = await _context.ScoutWatchlists
                .FirstOrDefaultAsync(w => w.ScoutId == scout.ScoutId && w.AthleteId == athleteId);
            if (entry is null)
                return NotFound("This athlete is not on your watchlist.");

            _context.ScoutWatchlists.Remove(entry);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // PUT: api/Scout/watchlist/{athleteId}/tag
        // Assigns (or clears, if Tag is null) a quick tag on an
        // already-shortlisted athlete — used by the long-press tag menu
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpPut("watchlist/{athleteId}/tag")]
        public async Task<IActionResult> AssignTag(int athleteId, AssignTagDto dto)
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var entry = await _context.ScoutWatchlists
                .FirstOrDefaultAsync(w => w.ScoutId == scout.ScoutId && w.AthleteId == athleteId);
            if (entry is null)
                return NotFound("This athlete is not on your watchlist. Shortlist them first.");

            entry.Tag = dto.Tag;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // GET: api/Scout/scouted
        // Full list of athletes this scout has viewed (distinct),
        // most recently viewed first
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("scouted")]
        public async Task<ActionResult<List<DiscoverAthleteDto>>> GetScoutedAthletes()
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var athleteIdsByLastView = await _context.ScoutViews
                .Where(v => v.ScoutId == scout.ScoutId)
                .GroupBy(v => v.AthleteId)
                .Select(g => new { AthleteId = g.Key, LastViewed = g.Max(v => v.ViewedDate) })
                .OrderByDescending(x => x.LastViewed)
                .ToListAsync();

            var athleteIds = athleteIdsByLastView.Select(x => x.AthleteId).ToList();

            var athletes = await _context.Athletes
                .Where(a => athleteIds.Contains(a.AthleteId))
                .ToListAsync();

            var myFavoriteIds = await _context.ScoutFavorites
                .Where(f => f.ScoutId == scout.ScoutId)
                .Select(f => f.AthleteId)
                .ToListAsync();

            var results = new List<DiscoverAthleteDto>();
            foreach (var athlete in athletes)
            {
                var verifiedRatings = await _context.PlayerStatistics
                    .Where(s => s.AthleteId == athlete.AthleteId && s.Verified && s.MatchRating != null)
                    .Select(s => s.MatchRating!.Value)
                    .ToListAsync();

                double? avgRating = verifiedRatings.Count > 0 ? (double)verifiedRatings.Average() : null;

                results.Add(new DiscoverAthleteDto
                {
                    AthleteId = athlete.AthleteId,
                    Name = athlete.Name,
                    Sport = athlete.Sport,
                    Position = athlete.Position,
                    Region = athlete.Region,
                    ProfilePhoto = athlete.ProfilePhoto,
                    Verified = athlete.Verified,
                    AverageRating = avgRating.HasValue ? Math.Round(avgRating.Value, 1) : null,
                    TopRated = avgRating.HasValue && avgRating.Value >= 8.5,
                    IsFavorited = myFavoriteIds.Contains(athlete.AthleteId)
                });
            }

            // preserve the most-recently-viewed-first order from athleteIds
            var ordered = athleteIds
                .Select(id => results.FirstOrDefault(r => r.AthleteId == id))
                .Where(r => r != null)
                .ToList();

            return Ok(ordered);
        }

        //====================================================
        // GET: api/Scout/recruited
        // Athletes whose recruitment offer from this scout has been
        // genuinely accepted — not just sent. An offer only reaches
        // "Accepted" once the athlete (and, for minors, their parent
        // too) has actually said yes.
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("recruited")]
        public async Task<ActionResult<List<DiscoverAthleteDto>>> GetRecruitedAthletes()
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var acceptedAthleteIds = await _context.RecruitmentOffers
                .Where(o => o.ScoutId == scout.ScoutId && o.Status == "Accepted")
                .Select(o => o.AthleteId)
                .Distinct()
                .ToListAsync();

            var athletes = await _context.Athletes
                .Where(a => acceptedAthleteIds.Contains(a.AthleteId))
                .ToListAsync();

            var results = new List<DiscoverAthleteDto>();
            foreach (var athlete in athletes)
            {
                var verifiedRatings = await _context.PlayerStatistics
                    .Where(s => s.AthleteId == athlete.AthleteId && s.Verified && s.MatchRating != null)
                    .Select(s => s.MatchRating!.Value)
                    .ToListAsync();

                double? avgRating = verifiedRatings.Count > 0 ? (double)verifiedRatings.Average() : null;

                results.Add(new DiscoverAthleteDto
                {
                    AthleteId = athlete.AthleteId,
                    Name = athlete.Name,
                    Sport = athlete.Sport,
                    Position = athlete.Position,
                    Region = athlete.Region,
                    ProfilePhoto = athlete.ProfilePhoto,
                    Verified = athlete.Verified,
                    AverageRating = avgRating.HasValue ? Math.Round(avgRating.Value, 1) : null,
                    TopRated = avgRating.HasValue && avgRating.Value >= 8.5,
                    IsFavorited = false
                });
            }

            return Ok(results);
        }

    }
}