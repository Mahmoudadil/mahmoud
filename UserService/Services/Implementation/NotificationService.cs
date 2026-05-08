using Microsoft.EntityFrameworkCore;
using UserService.Database;
using UserService.DTOs.Notification;
using UserService.Models;
using UserService.Services.Abstraction;

namespace UserService.Services.Implementation
{
    public class NotificationService:INotificationService
    {
        private readonly UserDbContext _db;

        public NotificationService(UserDbContext db)
        {
            _db = db;
        }

        public async Task Send(CreateNotificationDto dto)
        {
            var notification = new Notification
            {
                UserId = dto.UserId,
                OrderId = dto.OrderId,
                Title = dto.Title,
                Message = dto.Message,
                CreatedAt = DateTime.UtcNow
            };

            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(string userId)
        {
            return await _db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationResponseDto
                {
                    Id = n.Id,
                    UserId = n.UserId,
                    OrderId = n.OrderId,    
                    Title = n.Title,
                    Message = n.Message,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<bool> DeleteNotificationAsync(int notificationId, string userId)
        {
            var notification = await _db.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

            if (notification == null)
                return false;

            _db.Notifications.Remove(notification);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ClearAllAsync(string userId)
        {
            var notifications = await _db.Notifications
                .Where(n => n.UserId == userId)
                .ToListAsync();

            if (!notifications.Any())
                return false;

            _db.Notifications.RemoveRange(notifications);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
