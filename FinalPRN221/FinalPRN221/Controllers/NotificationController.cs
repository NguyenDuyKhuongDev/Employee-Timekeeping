using FinalPRN221.MongoDb.model;
using FinalPRN221.MongoDb.services;
using Microsoft.AspNetCore.Mvc;

namespace FinalPRN221.Controllers
{
    public class NotificationController : Controller
    {
        public readonly ChatService _chatService;

        public NotificationController(ChatService chatService)
        {
            _chatService = chatService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification(string DepartmentId, string message)
        {
            if (string.IsNullOrEmpty(message)) return RedirectToAction("Index", "Home");
            if (DepartmentId != "All")
            {
                CreateNotificationForDepartment(DepartmentId, message);
                return RedirectToAction("Index", "Home");
            }
            var notification = new ChatMessage()
            {
                Message = message,
                ReceiverName = null,
                SenderName = "Admin",
                Timestamp = DateTime.Now,
            };
            await _chatService.SendMessageAsync(notification);
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> CreateNotificationForDepartment(string DepartmentId, string message)
        {
            if (string.IsNullOrEmpty(message) || string.IsNullOrEmpty(DepartmentId)) return RedirectToAction("Index", "Home");

            var notification = new ChatMessage()
            {
                DepartmentId = DepartmentId,
                Message = message,
                ReceiverName = null,
                SenderName = "Admin",
                Timestamp = DateTime.Now,
            };
            await _chatService.SendMessageAsync(notification);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteNotification(string notificationId)
        {
            if (string.IsNullOrEmpty(notificationId)) return RedirectToAction("Index", "Home");
            await _chatService.DeleteMesage(notificationId);
            return RedirectToAction("Index", "Home");
        }
    }
}