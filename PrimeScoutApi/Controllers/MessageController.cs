using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.MessageDtos;
using PrimeScoutAPIs.Data;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly PrimeScoutContext _context;

        public MessageController(PrimeScoutContext context)
        {
            _context = context;
        }

        private int? GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }

        //====================================================
        // GET: api/Message/conversations
        // List of everyone the current user has messaged, most recent first
        //====================================================
        [Authorize]
        [HttpGet("conversations")]
        public async Task<ActionResult<List<ConversationDto>>> GetConversations()
        {
            var userId = GetCurrentUserId();
            if (userId is null)
                return Unauthorized();

            var myMessages = await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderByDescending(m => m.DateSent)
                .ToListAsync();
                    
                        


            var conversations = myMessages
                .Where(m => m.SenderId != null && m.ReceiverId != null)
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId!.Value : m.SenderId!.Value)
                .Select(g =>
                {
                    var last = g.First(); // already ordered desc, so first = most recent
                    return new ConversationDto
                    {
                        OtherUserId = g.Key,
                        LastMessageText = last.MessageText,
                        LastMessageDate = last.DateSent,
                        LastMessageFromMe = last.SenderId == userId
                    };
                })
                .OrderByDescending(c => c.LastMessageDate)
                .ToList();

                     

            // Resolve display names per role
            var otherIds = conversations.Select(c => c.OtherUserId).ToList();
            var users = await _context.Users.Where(u => otherIds.Contains(u.UserId)).ToListAsync();

            foreach (var convo in conversations)
            {
                var user = users.FirstOrDefault(u => u.UserId == convo.OtherUserId);
                if (user is null) continue;

                convo.OtherUserName = user.Role switch
                {
                    "Athlete" => (await _context.Athletes.FirstOrDefaultAsync(a => a.UserId == user.UserId))?.Name,
                    "Coach" => (await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == user.UserId))?.Name,
                    "Parent" => (await _context.Parents.FirstOrDefaultAsync(p => p.UserId == user.UserId))?.Name,
                    _ => null
                };
                convo.UnreadCount = myMessages.Count(m =>
                m.SenderId == convo.OtherUserId && m.ReceiverId == userId && !m.IsRead);
            }

            return Ok(conversations);
        }

        
        [Authorize]
        [HttpGet("{otherUserId}")]
        public async Task<ActionResult<List<MessageDto>>> GetConversationHistory(int otherUserId)
        {
            var userId = GetCurrentUserId();
            if (userId is null)
                return Unauthorized();

            var messages = await _context.Messages
                .Where(m => (m.SenderId == userId && m.ReceiverId == otherUserId)
                         || (m.SenderId == otherUserId && m.ReceiverId == userId))
                .Where(m => m.SenderId != null && m.ReceiverId != null && m.MessageText != null && m.DateSent != null)
                .OrderBy(m => m.DateSent)
                .Select(m => new MessageDto
                {
                    MessageId = m.MessageId,
                    SenderId = m.SenderId!.Value,
                    ReceiverId = m.ReceiverId!.Value,
                    MessageText = m.MessageText!,
                    DateSent = m.DateSent!.Value,
                    IsRead = m.IsRead,
                })
                .ToListAsync();

            return Ok(messages);
        }


    }
}
