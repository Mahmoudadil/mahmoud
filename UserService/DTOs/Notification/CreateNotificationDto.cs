namespace UserService.DTOs.Notification
{
    public class CreateNotificationDto
    {
        public string UserId { get; set; }
        public int OrderId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
