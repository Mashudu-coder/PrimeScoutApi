using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos.MessageDtos;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace PrimeScoutApi.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly PrimeScoutContext _context;
        private static readonly ConcurrentDictionary<int, int> OnlineUsers = new();

        public ChatHub(PrimeScoutContext context)
        {
            _context = context;
        }

        private int? GetCurrentUserId()
        {
            var claim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }

        public async Task SendMessage(int receiverId, string messageText)
        {
            var senderId = GetCurrentUserId();
            if (senderId is null)
                throw new HubException("Unauthorized.");

            if (string.IsNullOrWhiteSpace(messageText))
                throw new HubException("Message text is required.");

            bool receiverExists = await _context.Users.AnyAsync(u => u.UserId == receiverId);
            if (!receiverExists)
                throw new HubException("Recipient not found.");

            var sentDate = DateTime.UtcNow;

            var message = new Message
            {
                SenderId = senderId.Value,
                ReceiverId = receiverId,
                MessageText = messageText,
                DateSent = sentDate
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            var dto = new MessageDto
            {
                MessageId = message.MessageId,
                SenderId = senderId.Value,
                ReceiverId = receiverId,
                MessageText = messageText,
                DateSent = sentDate
            };

            await Clients.User(receiverId.ToString()).SendAsync("ReceiveMessage", dto);
            await Clients.User(senderId.Value.ToString()).SendAsync("ReceiveMessage", dto);
        }

        public override async Task OnConnectedAsync()
        {
            var userId = GetCurrentUserId();
            if (userId is not null)
            {
                OnlineUsers.AddOrUpdate(userId.Value, 1, (_, count) => count + 1);
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetCurrentUserId();
            if (userId is not null)
            {
                OnlineUsers.AddOrUpdate(userId.Value, 0, (_, count) => Math.Max(0, count - 1));
                if (OnlineUsers[userId.Value] == 0)
                    OnlineUsers.TryRemove(userId.Value, out _);
            }
            await base.OnDisconnectedAsync(exception);
        }

        public Task<bool> IsOnline(int userId)
        {
            return Task.FromResult(OnlineUsers.ContainsKey(userId));
        }

        public async Task MarkThreadAsRead(int otherUserId)
        {
            var myId = GetCurrentUserId();
            if (myId is null) return;

            var unread = await _context.Messages
                .Where(m => m.SenderId == otherUserId && m.ReceiverId == myId && !m.IsRead)
                .ToListAsync();

            if (unread.Count == 0) return;

            foreach (var m in unread) m.IsRead = true;
            await _context.SaveChangesAsync();

            await Clients.User(otherUserId.ToString()).SendAsync("MessagesRead", myId);
        }
    }
}