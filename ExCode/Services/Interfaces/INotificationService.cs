using ExCode.Models;

namespace ExCode.Services.Interfaces
{
    public interface INotificationService
    {
        Task<List<NotificationModel>> GetListNotificationByType(TypeNoti type);
        Task<NotificationResponse> DeleteNotification(int id);
    }
}
