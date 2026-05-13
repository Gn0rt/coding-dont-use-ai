using ExCode.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ExCode.Models;

namespace ExCode.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult<List<NotificationModel>>> GetNotiByType(TypeNoti type)
        {
            var notifications = await _notificationService.GetListNotificationByType(type);
            return PartialView("_NotificationList", notifications);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var result = await _notificationService.DeleteNotification(id);
            if (result != null)
            {
                return Json(new { success = result.success, message = result.message });
            }
            return Json(new { success = result.success, message = result.message });
        }
    }
}
