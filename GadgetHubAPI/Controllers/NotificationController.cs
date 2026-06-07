using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetCustomerNotifications(int customerId)
        {
            try
            {
                var notifications = await _notificationService.GetCustomerNotificationsAsync(customerId);
                return Ok(new { success = true, notifications });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("distributor/{distributorId}")]
        public async Task<IActionResult> GetDistributorNotifications(int distributorId)
        {
            try
            {
                var notifications = await _notificationService.GetDistributorNotificationsAsync(distributorId);
                return Ok(new { success = true, notifications });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("customer/{customerId}/unread")]
        public async Task<IActionResult> GetUnreadCustomerNotifications(int customerId)
        {
            try
            {
                var notifications = await _notificationService.GetUnreadCustomerNotificationsAsync(customerId);
                return Ok(new { success = true, notifications });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("distributor/{distributorId}/unread")]
        public async Task<IActionResult> GetUnreadDistributorNotifications(int distributorId)
        {
            try
            {
                var notifications = await _notificationService.GetUnreadDistributorNotificationsAsync(distributorId);
                return Ok(new { success = true, notifications });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{notificationId}/read")]
        public async Task<IActionResult> MarkAsRead(int notificationId)
        {
            try
            {
                var success = await _notificationService.MarkAsReadAsync(notificationId);
                if (success)
                {
                    return Ok(new { success = true, message = "Notification marked as read" });
                }

                return BadRequest(new { success = false, message = "Failed to mark notification as read" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationRequest request)
        {
            try
            {
                var success = await _notificationService.CreateNotificationAsync(request);
                if (success)
                {
                    return Ok(new { success = true, message = "Notification created successfully" });
                }

                return BadRequest(new { success = false, message = "Failed to create notification" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{notificationId}")]
        public async Task<IActionResult> DeleteNotification(int notificationId)
        {
            try
            {
                var success = await _notificationService.DeleteNotificationAsync(notificationId);
                if (success)
                {
                    return Ok(new { success = true, message = "Notification deleted successfully" });
                }

                return BadRequest(new { success = false, message = "Failed to delete notification" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
} 