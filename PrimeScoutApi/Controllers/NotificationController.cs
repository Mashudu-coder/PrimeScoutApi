using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos;
using PrimeScoutApi.Models.Dtos.NotificationDtos;
using PrimeScoutAPIs.Data;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly PrimeScoutContext _context;

        public NotificationController(PrimeScoutContext context)
        {
            _context = context;
        }

        private int? GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }

        //====================================================
        // GET: api/Notification/me
        //====================================================
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<List<NotificationDto>>> GetMyNotifications()
        {
            var userId = GetCurrentUserId();
            if (userId is null)
                return Unauthorized();

            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.DateCreated)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Message = n.Message,
                    Type = n.Type,
                    RelatedId = n.RelatedId,
                    IsRead = n.IsRead,
                    DateCreated = n.DateCreated
                })
                .ToListAsync();

            return Ok(notifications);
        }

        //====================================================
        // PUT: api/Notification/{id}/read
        //====================================================
        [Authorize]
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = GetCurrentUserId();
            if (userId is null)
                return Unauthorized();

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == id && n.UserId == userId);

            if (notification is null)
                return NotFound();

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //====================================================
        // DELETE: api/Notification/{id}
        // "Dismiss"
        //====================================================
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Dismiss(int id)
        {
            var userId = GetCurrentUserId();
            if (userId is null)
                return Unauthorized();

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == id && n.UserId == userId);

            if (notification is null)
                return NotFound();

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}