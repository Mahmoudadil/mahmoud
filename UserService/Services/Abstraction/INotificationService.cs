using UserService.DTOs.Notification;

namespace UserService.Services.Abstraction
{
    public interface INotificationService
    {
        Task Send(CreateNotificationDto dto);

        Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(string userId);

        Task<bool> DeleteNotificationAsync(int notificationId, string userId);
        Task<bool> ClearAllAsync(string userId);
    }
}
