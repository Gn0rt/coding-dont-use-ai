using ExCode.Models;
using ExCode.Services.Interfaces;
using System.Diagnostics;

namespace ExCode.Services.Implementation
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> _logger;
        private static List<NotificationModel> _notifications = new List<NotificationModel>
        {
            new NotificationModel {
                id = 1,
                title = "Info Notification",
                type = TypeNoti.All,
                content = "This is an info notification.",
                isRead = false,
                CreatedDate = DateTime.Now.AddMinutes(-10)

            },
            new NotificationModel {
                id = 2,
                title = "Info Notification",
                type = TypeNoti.Unread,
                content = "This is an info notification.",
                isRead = false,
                CreatedDate = DateTime.Now.AddMinutes(-10)

            }, 
            new NotificationModel {
                id = 3,
                title = "Info Notification",
                type = TypeNoti.Unread,
                content = "This is an info notification.",
                isRead = true,
                CreatedDate = DateTime.Now.AddMinutes(-10)

            },      
            new NotificationModel {
                id = 4,
                title = "Info Notification",
                type = TypeNoti.All,
                content = "This is an info notification.",
                isRead = false,
                CreatedDate = DateTime.Now.AddMinutes(-10)

            },   
            new NotificationModel {
                id = 5,
                title = "Info Notification",
                type = TypeNoti.System,
                content = "This is an info notification.",
                isRead = true,
                CreatedDate = DateTime.Now.AddMinutes(-10)

            },
        };
        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;
        }

        public async Task<List<NotificationModel>> GetListNotificationByType(TypeNoti typeNoti)
        {
            var result = typeNoti == TypeNoti.All 
                ? _notifications.ToList() 
                : _notifications.Where(n => n.type == typeNoti).ToList();
            
            _logger.LogInformation("Lấy danh sách thông báo theo loại: {TypeNoti}, Số lượng: {Count}", typeNoti, result.Count);
            await Task.Delay(2000); // Simulate network delay
            return result;
        }
        public async Task<NotificationResponse> DeleteNotification(int id)
        {
            var notification = _notifications.FirstOrDefault(n => n.id == id);
            _logger.LogInformation("Xóa thông báo với id: {Id}", id);
            if (notification != null)
            {
                _notifications.Remove(notification);
                await Task.Delay(1000);
                return new NotificationResponse
                {
                    message = "Xóa thông báo thành công",
                    success = true
                };
            }
            await Task.Delay(1000);
            return new NotificationResponse
            {
                message = "Không tìm thấy thông báo",
                success = false
            };
        }
    }
}
