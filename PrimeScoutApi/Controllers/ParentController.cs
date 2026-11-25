using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos;
using PrimeScoutApi.Models.Dtos.ParentDtos;
using PrimeScoutApi.Services;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentController : ControllerBase
    {
        private readonly PrimeScoutContext _context;
        private readonly NotificationService _notificationService;

        public ParentController(PrimeScoutContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        private async Task<Parent?> GetCurrentParentAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return null;
            return await _context.Parents.FirstOrDefaultAsync(p => p.UserId == userId);
        }

        //====================================================
        // GET: api/Parent/me
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpGet("me")]
        public async Task<ActionResult<ParentDto>> GetParent()
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");
            return Ok(new ParentDto
            {
                ParentId = parent.ParentId,
                UserId = parent.UserId,
                Name = parent.Name,
                ContactInfo = parent.ContactInfo,
                ConsentStatus = parent.ConsentStatus
            });
        }

        //====================================================
        // PUT: api/Parent/me
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateParent(UpdateParentDto dto)
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");
            if (!string.IsNullOrWhiteSpace(dto.Name)) parent.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.ContactInfo)) parent.ContactInfo = dto.ContactInfo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // GET: api/Parent/children
        // List all children linked to this parent (for child-picker UI)
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpGet("children")]
        public async Task<ActionResult<List<ChildSummaryDto>>> GetChildren()
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");
            var children = await _context.Athletes
                .Where(a => a.ParentId == parent.ParentId)
                .ToListAsync();
            var results = new List<ChildSummaryDto>();
            foreach (var child in children)
            {
                results.Add(await BuildChildSummaryAsync(child));
            }
            return Ok(results);
        }

        //====================================================
        // GET: api/Parent/children/{athleteId}
        // Full stat summary for one specific child (the dashboard card)
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpGet("children/{athleteId}")]
        public async Task<ActionResult<ChildSummaryDto>> GetChild(int athleteId)
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");
            var child = await _context.Athletes
                .FirstOrDefaultAsync(a => a.AthleteId == athleteId && a.ParentId == parent.ParentId);
            if (child is null)
                return NotFound("This athlete is not linked to your account.");
            return Ok(await BuildChildSummaryAsync(child));
        }

        private async Task<ChildSummaryDto> BuildChildSummaryAsync(Athlete child)
        {
            var verifiedStats = await _context.PlayerStatistics
                .Where(s => s.AthleteId == child.AthleteId && s.Verified)
                .ToListAsync();
            var ratings = verifiedStats.Where(s => s.MatchRating != null).Select(s => (double)s.MatchRating!.Value).ToList();
            return new ChildSummaryDto
            {
                AthleteId = child.AthleteId,
                Name = child.Name,
                Sport = child.Sport,
                Position = child.Position,
                Region = child.Region,
                ProfilePhoto = child.ProfilePhoto,
                TotalGoals = verifiedStats.Sum(s => s.Goals ?? 0),
                TotalAssists = verifiedStats.Sum(s => s.Assists ?? 0),
                MatchesPlayed = verifiedStats.Count,
                AverageRating = ratings.Count > 0 ? Math.Round(ratings.Average(), 1) : null
            };
        }

        //====================================================
        // GET: api/Parent/children/{athleteId}/consent-requests
        // Pending recruitment offers requiring this parent's approval —
        // the parent is the decision-maker for a minor's offers, same
        // as the existing signup-consent pattern elsewhere in the app.
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpGet("children/{athleteId}/consent-requests")]
        public async Task<ActionResult<List<ConsentRequestDto>>> GetConsentRequests(int athleteId)
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");
            var child = await _context.Athletes
                .FirstOrDefaultAsync(a => a.AthleteId == athleteId && a.ParentId == parent.ParentId);
            if (child is null)
                return NotFound("This athlete is not linked to your account.");
            var requests = await _context.RecruitmentOffers
                .Include(o => o.Scout)
                .Where(o => o.AthleteId == athleteId
                         && o.RequiresParentConsent
                         && o.ParentApproved == null)
                .OrderByDescending(o => o.DateSent)
                .Select(o => new ConsentRequestDto
                {
                    OfferId = o.OfferId,
                    AthleteId = o.AthleteId,
                    AthleteName = child.Name,
                    ScoutName = o.Scout.Name,
                    ScoutOrganization = o.Scout.Organization,
                    Title = o.Title,
                    EventDate = o.EventDate,
                    Location = o.Location,
                    AttachmentUrl = o.AttachmentUrl,
                    DateSent = o.DateSent,
                    ParentApproved = o.ParentApproved
                })
                .ToListAsync();
            return Ok(requests);
        }

        //====================================================
        // PUT: api/Parent/consent-requests/{offerId}
        // Parent approves or rejects a recruitment offer for their
        // child — this is the actual decision for a minor's offer.
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpPut("consent-requests/{offerId}")]
        public async Task<IActionResult> RespondToConsentRequest(int offerId, RespondToOfferDto dto)
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");
            var offer = await _context.RecruitmentOffers
                .Include(o => o.Athlete)
                .Include(o => o.Scout)
                .FirstOrDefaultAsync(o => o.OfferId == offerId);
            if (offer is null)
                return NotFound("Consent request not found.");
            if (offer.Athlete.ParentId != parent.ParentId)
                return Forbid("You can only respond to requests for your own children.");
            if (!offer.RequiresParentConsent)
                return BadRequest("This offer does not require parental consent.");

            offer.ParentApproved = dto.Approve;
            offer.DateResponded = DateTime.UtcNow;

            // The real fix: the approval case was never setting Status
            // at all before, meaning an approved offer could never
            // actually count as "Recruited" on the scout's side.
            offer.Status = dto.Approve ? "Accepted" : "Declined";

            await _context.SaveChangesAsync();

            if (offer.Athlete.UserId is not null)
            {
                await _notificationService.CreateAsync(
                    offer.Athlete.UserId.Value,
                    dto.Approve ? "Offer Approved!" : "Offer Declined",
                    dto.Approve
                        ? $"Your parent approved the recruitment offer from {offer.Scout.Name}."
                        : $"Your parent declined the recruitment offer from {offer.Scout.Name}.",
                    "RecruitmentOfferResponse",
                    offer.OfferId);
            }

            return NoContent();
        }

        //====================================================
        // GET: api/Parent/signup-consent-requests
        // Pending "new athlete account" approvals — DIFFERENT from the
        // recruitment-offer consent requests above. This is for a minor
        // athlete's account signup, not a scout's recruitment offer.
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpGet("signup-consent-requests")]
        public async Task<ActionResult<List<SignupConsentRequestDto>>> GetSignupConsentRequests()
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");

            var requests = await _context.ParentLinkRequests
                .Where(r => r.ParentId == parent.ParentId && r.Status == "Pending")
                .Join(_context.Athletes,
                    r => r.AthleteId,
                    a => a.AthleteId,
                    (r, a) => new SignupConsentRequestDto
                    {
                        RequestId = r.RequestId,
                        AthleteId = r.AthleteId,
                        AthleteName = a.Name,
                        DateRequested = r.DateRequested
                    })
                .ToListAsync();

            return Ok(requests);
        }

        //====================================================
        // PUT: api/Parent/signup-consent-requests/{requestId}
        // Parent approves or rejects a minor athlete's account signup
        //====================================================
        [Authorize(Roles = "Parent")]
        [HttpPut("signup-consent-requests/{requestId}")]
        public async Task<IActionResult> RespondToSignupConsent(int requestId, RespondToSignupConsentDto dto)
        {
            var parent = await GetCurrentParentAsync();
            if (parent is null)
                return NotFound("Parent profile not found.");

            var request = await _context.ParentLinkRequests
                .FirstOrDefaultAsync(r => r.RequestId == requestId && r.ParentId == parent.ParentId);

            if (request is null)
                return NotFound("Consent request not found.");

            var athlete = await _context.Athletes.FirstOrDefaultAsync(a => a.AthleteId == request.AthleteId);
            if (athlete is null)
                return NotFound("Athlete not found.");

            request.Status = dto.Approve ? "Approved" : "Rejected";
            request.DateResponded = DateTime.UtcNow;

            if (dto.Approve)
            {
                athlete.ParentId = parent.ParentId;
                athlete.AccountLocked = false;
            }

            await _context.SaveChangesAsync();

            if (athlete.UserId is not null)
            {
                await _notificationService.CreateAsync(
                    athlete.UserId.Value,
                    dto.Approve ? "Account Approved!" : "Account Not Approved",
                    dto.Approve
                        ? "Your parent approved your account. You can now log in!"
                        : "Your parent did not approve your account. Please contact them for more information.",
                    "SignupConsentResponse",
                    request.RequestId);
            }

            return NoContent();
        }

        //====================================================
        // GET: api/Parent
        //====================================================
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<ParentDto>>> GetAllParents()
        {
            var parents = await _context.Parents.ToListAsync();
            return Ok(parents.Select(p => new ParentDto
            {
                ParentId = p.ParentId,
                UserId = p.UserId,
                Name = p.Name,
                ContactInfo = p.ContactInfo,
                ConsentStatus = p.ConsentStatus
            }).ToList());
        }

        //====================================================
        // GET: api/Parent/{id}
        //====================================================
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ParentDto>> GetParentById(int id)
        {
            var parent = await _context.Parents.FirstOrDefaultAsync(p => p.ParentId == id);
            if (parent is null)
                return NotFound();
            return Ok(new ParentDto
            {
                ParentId = parent.ParentId,
                UserId = parent.UserId,
                Name = parent.Name,
                ContactInfo = parent.ContactInfo,
                ConsentStatus = parent.ConsentStatus
            });
        }
    }

    // ============================================================
    // New DTOs for the signup-consent flow — add these here, or in
    // your Models/Dtos/ParentDtos.cs file if that's where the others live.
    // ============================================================
    public class SignupConsentRequestDto
    {
        public int RequestId { get; set; }
        public int AthleteId { get; set; }
        public string? AthleteName { get; set; }
        public DateTime DateRequested { get; set; }
    }

    public class RespondToSignupConsentDto
    {
        public bool Approve { get; set; }
    }
}