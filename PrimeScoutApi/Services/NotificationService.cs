using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;

namespace PrimeScoutApi.Services
{
    public class NotificationService
    {
        private readonly PrimeScoutContext _context;

        public NotificationService(PrimeScoutContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(int userId, string title, string message, string type, int? relatedId = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                RelatedId = relatedId,
                DateCreated = DateTime.UtcNow,
                IsRead = false
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }
    }
}