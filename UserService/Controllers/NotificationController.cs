using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserService.Services.Abstraction;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyNotifications()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized("You are not authorized");

            var userId =userIdClaim;

            var result = await _notificationService.GetUserNotificationsAsync(userId);

            return Ok(result);
        } 

        [HttpDelete("{notId}")]
        public async Task<IActionResult> Delete(int notId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized("You are not authorized");

            var userId = userIdClaim;
            var result = await _notificationService.DeleteNotificationAsync(notId, userId);

            if (!result)
                return NotFound(new { message = "Notification not found" });

            return Ok(new { message = "Deleted successfully" });
        }

        [HttpDelete("clear-all")]
        public async Task<IActionResult> ClearAll()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized("You are not authorized");

            var userId = userIdClaim;
            var result = await _notificationService.ClearAllAsync(userId);

            if (!result)
                return BadRequest(new { message = "No notifications to clear" });

            return Ok(new { message = "All notifications cleared" });
        }
    }
}
