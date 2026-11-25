using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.MediumDtos;
using PrimeScoutApi.Services;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MediaController : ControllerBase
    {
        private readonly PrimeScoutContext _context;
        private readonly NotificationService _notificationService;

        public MediaController(PrimeScoutContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }
        //Athlets Posting/Creating Video Highlight or Photo Post Functions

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

        private async Task<Scout?> GetCurrentScoutAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;

            return await _context.Scouts.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        private static readonly string[] ValidFileTypes = { "Photo", "Video" };


        //====================================================
        // Helper: project a Medium (+ Athlete) into a FeedPostDto
        //====================================================
        private IQueryable<FeedPostDto> ProjectFeed(IQueryable<Medium> query, int? currentAthleteId)
        {
            return query.Select(m => new FeedPostDto
            {
                MediaId = m.MediaId,
                AthleteId = m.AthleteId,
                AthleteName = m.Athlete != null ? m.Athlete.Name : null,
                Sport = m.Athlete != null ? m.Athlete.Sport : null,
                Position = m.Athlete != null ? m.Athlete.Position : null,
                AthleteProfilePhoto = m.Athlete != null ? m.Athlete.ProfilePhoto : null,
                FileType = m.FileType,
                FileUrl = m.FileUrl,
                Caption = m.Caption,
                UploadDate = m.UploadDate,
                Verified = m.Verified,
                Rejected = m.Rejected,
                LikeCount = m.MediaLikes.Count,
                CommentCount = m.MediaComments.Count,
                LikedByMe = currentAthleteId != null && m.MediaLikes.Any(l => l.AthleteId == currentAthleteId)
            });
        }

        //====================================================
        // POST: api/Media
        // Athlete creates a post (photo = instant, video = pending verification)
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpPost]
        public async Task<ActionResult<FeedPostDto>> CreatePost(AddPostDto dto)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            if (string.IsNullOrWhiteSpace(dto.FileType) || !ValidFileTypes.Contains(dto.FileType))
                return BadRequest($"FileType must be one of: {string.Join(", ", ValidFileTypes)}.");

            if (string.IsNullOrWhiteSpace(dto.FileUrl))
                return BadRequest("FileUrl is required.");

            // Server-side safety net matching the client-side check in
            // Upload.js — the frontend already rejects oversized videos
            // before uploading, but this guards against anyone bypassing
            // the app entirely and calling the API directly.
            const long maxVideoFileSizeBytes = 50L * 1024 * 1024; // 50MB
            if (dto.FileType == "Video" && dto.FileSize is not null && dto.FileSize > maxVideoFileSizeBytes)
            {
                double sizeMb = dto.FileSize.Value / (1024.0 * 1024.0);
                return BadRequest($"Video is too large ({sizeMb:F1}MB). Maximum allowed size is 50MB.");
            }

            var media = new Medium
            {
                AthleteId = athlete.AthleteId,
                FileType = dto.FileType,
                FileUrl = dto.FileUrl,
                FileSize = dto.FileSize,
                Caption = dto.Caption,
                UploadDate = DateTime.UtcNow,
                Verified = dto.FileType == "Photo", // photos post immediately, videos wait for Coach
                Rejected = false
            };

            _context.Media.Add(media);
            await _context.SaveChangesAsync();

            return Ok(new FeedPostDto
            {
                MediaId = media.MediaId,
                AthleteId = media.AthleteId,
                AthleteName = athlete.Name,
                Sport = athlete.Sport,
                Position = athlete.Position,
                AthleteProfilePhoto = athlete.ProfilePhoto,
                FileType = media.FileType,
                FileUrl = media.FileUrl,
                Caption = media.Caption,
                UploadDate = media.UploadDate,
                Verified = media.Verified,
                LikeCount = 0,
                CommentCount = 0,
                LikedByMe = false
            });
        }

        [Authorize]
        [HttpGet("feed")]
        public async Task<ActionResult<List<FeedPostDto>>> GetFeed()
        {
            var athlete = await GetCurrentAthleteAsync(); // null if the caller isn't an Athlete

            var query = _context.Media
                .Include(m => m.Athlete)
                .Where(m => m.FileType == "Photo" || (m.FileType == "Video" && m.Verified == true))
                .OrderByDescending(m => m.UploadDate);

            var feed = await ProjectFeed(query, athlete?.AthleteId).ToListAsync();

            return Ok(feed);
        }

        [Authorize(Roles = "Athlete")]
        [HttpGet("me")]
        public async Task<ActionResult<List<FeedPostDto>>> GetMyPosts()
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            var query = _context.Media
                .Include(m => m.Athlete)
                .Where(m => m.AthleteId == athlete.AthleteId)
                .OrderByDescending(m => m.UploadDate);

            var posts = await ProjectFeed(query, athlete.AthleteId).ToListAsync();

            return Ok(posts);
        }

        //====================================================
        // GET: api/Media/{id}
        //====================================================
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<FeedPostDto>> GetPostById(int id)
        {
            var athlete = await GetCurrentAthleteAsync();

            var query = _context.Media
                .Include(m => m.Athlete)
                .Where(m => m.MediaId == id);

            var post = await ProjectFeed(query, athlete?.AthleteId).FirstOrDefaultAsync();
            if (post is null)
                return NotFound();

            return Ok(post);
        }

        //====================================================
        // POST: api/Media/{id}/like
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpPost("{id}/like")]
        public async Task<IActionResult> LikePost(int id)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            bool mediaExists = await _context.Media.AnyAsync(m => m.MediaId == id);
            if (!mediaExists)
                return NotFound("Post not found.");

            bool alreadyLiked = await _context.MediaLikes
                .AnyAsync(l => l.MediaId == id && l.AthleteId == athlete.AthleteId);
            if (alreadyLiked)
                return BadRequest("You already liked this post.");

            _context.MediaLikes.Add(new MediaLike
            {
                MediaId = id,
                AthleteId = athlete.AthleteId
            });

            await _context.SaveChangesAsync();

            var media = await _context.Media.FirstOrDefaultAsync(m => m.MediaId == id);
            if (media?.AthleteId is not null && media.AthleteId != athlete.AthleteId)
            {
                var ownerUserId = (await _context.Athletes.FirstOrDefaultAsync(a => a.AthleteId == media.AthleteId))?.UserId;
                if (ownerUserId is not null)
                {
                    await _notificationService.CreateAsync(
                        ownerUserId.Value,
                        "New Like",
                        $"{athlete.Name} liked your post.",
                        "Like",
                        id);
                }
            }

            return NoContent();
        }

        //====================================================
        // DELETE: api/Media/{id}/like
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpDelete("{id}/like")]
        public async Task<IActionResult> UnlikePost(int id)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            var like = await _context.MediaLikes
                .FirstOrDefaultAsync(l => l.MediaId == id && l.AthleteId == athlete.AthleteId);
            if (like is null)
                return NotFound("You haven't liked this post.");

            _context.MediaLikes.Remove(like);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        //====================================================
        // POST: api/Media/{id}/comments
        //====================================================
        [Authorize(Roles = "Athlete")]
        [HttpPost("{id}/comments")]
        public async Task<ActionResult<MediaCommentDto>> AddComment(int id, AddCommentDto dto)
        {
            var athlete = await GetCurrentAthleteAsync();
            if (athlete is null)
                return NotFound("Athlete profile not found.");

            var media = await _context.Media.FirstOrDefaultAsync(m => m.MediaId == id);
            if (media is null)
                return NotFound("Post not found.");

            if (string.IsNullOrWhiteSpace(dto.CommentText))
                return BadRequest("Comment text is required.");

            var comment = new MediaComment
            {
                MediaId = id,
                AthleteId = athlete.AthleteId,
                CommentText = dto.CommentText,
                CommentDate = DateTime.UtcNow
            };

            _context.MediaComments.Add(comment);
            await _context.SaveChangesAsync();

            if (media.AthleteId is not null && media.AthleteId != athlete.AthleteId)
            {
                var ownerUserId = (await _context.Athletes.FirstOrDefaultAsync(a => a.AthleteId == media.AthleteId))?.UserId;
                if (ownerUserId is not null)
                {
                    await _notificationService.CreateAsync(
                        ownerUserId.Value,
                        "New Comment",
                        $"{athlete.Name} commented: \"{dto.CommentText}\"",
                        "Comment",
                        id);
                }
            }

            return Ok(new MediaCommentDto
            {
                MediaCommentId = comment.MediaCommentId,
                AthleteId = comment.AthleteId,
                AthleteName = athlete.Name,
                AthleteProfilePhoto = athlete.ProfilePhoto,
                CommentText = comment.CommentText,
                CommentDate = comment.CommentDate
            });
        }

        //====================================================
        // GET: api/Media/{id}/comments
        //====================================================
        [Authorize]
        [HttpGet("{id}/comments")]
        public async Task<ActionResult<List<MediaCommentDto>>> GetComments(int id)
        {
            var comments = await _context.MediaComments
                .Include(c => c.Athlete)
                .Where(c => c.MediaId == id)
                .OrderBy(c => c.CommentDate)
                .Select(c => new MediaCommentDto
                {
                    MediaCommentId = c.MediaCommentId,
                    AthleteId = c.AthleteId,
                    AthleteName = c.Athlete != null ? c.Athlete.Name : null,
                    AthleteProfilePhoto = c.Athlete != null ? c.Athlete.ProfilePhoto : null,
                    CommentText = c.CommentText,
                    CommentDate = c.CommentDate
                })
                .ToListAsync();

            return Ok(comments);
        }

        //====================================================
        // GET: api/Media/pending
        // Coach views videos from their team's athletes still awaiting a
        // decision — explicitly excludes rejected ones, otherwise a
        // rejected video would keep reappearing here forever, since
        // "not yet verified" and "rejected" would both just be false.
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpGet("pending")]
        public async Task<ActionResult<List<FeedPostDto>>> GetPendingVideos()
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var query = _context.Media
                .Include(m => m.Athlete)
                .Where(m => m.FileType == "Video"
                         && m.Verified == false
                         && m.Rejected == false
                         && m.Athlete != null
                         && m.Athlete.Team != null
                         && m.Athlete.Team.CoachId == coach.CoachId)
                .OrderBy(m => m.UploadDate);

            var pending = await ProjectFeed(query, null).ToListAsync();

            return Ok(pending);
        }

        //====================================================
        // PUT: api/Media/{id}/verify
        // Coach approves/rejects a pending video from their own team
        //====================================================
        [Authorize(Roles = "Coach")]
        [HttpPut("{id}/verify")]
        public async Task<IActionResult> VerifyMedia(int id, VerifyMediaDto dto)
        {
            var coach = await GetCurrentCoachAsync();
            if (coach is null)
                return NotFound("Coach profile not found.");

            var media = await _context.Media
                .Include(m => m.Athlete)
                    .ThenInclude(a => a!.Team)
                .FirstOrDefaultAsync(m => m.MediaId == id);

            if (media is null)
                return NotFound("Post not found.");

            if (media.Athlete?.Team?.CoachId != coach.CoachId)
                return Forbid("You can only verify media from athletes on your own team.");

            media.Verified = dto.Approve;
            media.Rejected = !dto.Approve;
            media.VerifiedByCoachId = coach.CoachId;

            await _context.SaveChangesAsync();

            if (media.Athlete?.UserId is not null)
            {
                await _notificationService.CreateAsync(
                    media.Athlete.UserId.Value,
                    dto.Approve ? "Video Verified" : "Video Rejected",
                    dto.Approve
                        ? "Your highlight video has been verified and is now visible on the feed."
                        : "Your highlight video was not approved by your coach.",
                    "MediaVerification",
                    media.MediaId);
            }

            return NoContent();
        }

        //====================================================
        // GET: api/Media/GetAthleteMedia/{athleteId}
        // Public view — only verified media is shown
        //====================================================
        [Authorize]
        [HttpGet("GetAthleteMedia/{athleteId}")]
        public async Task<ActionResult<List<FeedPostDto>>> GetAthleteMediaPublic(int athleteId)
        {
            var media = await _context.Media
                .Where(m => m.AthleteId == athleteId && (m.FileType == "Photo" || m.Verified == true))
                .Join(_context.Athletes,
                    m => m.AthleteId,
                    a => a.AthleteId,
                    (m, a) => new FeedPostDto
                    {
                        MediaId = m.MediaId,
                        AthleteName = a.Name,
                        Sport = a.Sport,
                        Position = a.Position,
                        AthleteProfilePhoto = a.ProfilePhoto,
                        FileType = m.FileType,
                        FileUrl = m.FileUrl,
                        Caption = m.Caption,
                        UploadDate = m.UploadDate,
                        Verified = m.Verified,
                        LikeCount = _context.MediaLikes.Count(l => l.MediaId == m.MediaId),
                        CommentCount = _context.MediaComments.Count(c => c.MediaId == m.MediaId),
                        LikedByMe = false // not relevant for a public view context; keep false
                    })
                .OrderByDescending(m => m.UploadDate)
                .ToListAsync();

            return Ok(media);
        }

        //====================================================
        // GET: api/Media/ScoutFeed
        // Every verified highlight video platform-wide, for the scout's
        // swipeable feed. No team scoping, no sport filtering — genuinely
        // everything, shuffled client-side by the frontend. Includes the
        // extra athlete fields (recommended, birth year, region, dominant
        // side, and whether the calling scout has already shortlisted
        // them) that only this feed actually needs.
        //====================================================
        [Authorize(Roles = "Scout")]
        [HttpGet("ScoutFeed")]
        public async Task<ActionResult<List<ScoutFeedVideoDto>>> GetScoutFeed()
        {
            var scout = await GetCurrentScoutAsync();
            if (scout is null)
                return NotFound("Scout profile not found.");

            var shortlistedIds = await _context.ScoutWatchlists
                .Where(w => w.ScoutId == scout.ScoutId)
                .Select(w => w.AthleteId)
                .ToListAsync();

            var videos = await _context.Media
                .Include(m => m.Athlete)
                .Where(m => m.FileType == "Video" && m.Verified == true && m.Athlete != null)
                .Select(m => new ScoutFeedVideoDto
                {
                    MediaId = m.MediaId,
                    AthleteId = m.AthleteId ?? 0,
                    AthleteName = m.Athlete!.Name,
                    AthleteProfilePhoto = m.Athlete.ProfilePhoto,
                    AthleteVerified = m.Athlete.Verified == true,
                    Recommended = m.Athlete.Recommended == true,
                    Position = m.Athlete.Position,
                    BirthYear = m.Athlete.DateOfBirth.HasValue ? m.Athlete.DateOfBirth.Value.Year : (int?)null,
                    Region = m.Athlete.Region,
                    DominantSide = m.Athlete.DominantSide,
                    FileUrl = m.FileUrl,
                    Caption = m.Caption,
                    UploadDate = m.UploadDate ?? DateTime.MinValue
                })
                .OrderByDescending(v => v.UploadDate)
                .ToListAsync();

            foreach (var v in videos)
            {
                v.IsShortlisted = shortlistedIds.Contains(v.AthleteId);
            }

            return Ok(videos);
        }

    }
}