using FinalPRN221.Models;
using FinalPRN221.MongoDb.services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FinalPRN221.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ChatService _chatService;
        private UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDBContext _context;
        private const string DEFAULT_DEPARTMENT_ID = "5";

        public HomeController(ILogger<HomeController> logger, UserManager<ApplicationUser> userManager, ChatService chatService, ApplicationDBContext context)
        {
            _logger = logger;
            _chatService = chatService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Index", "Home");
            var userName = User.Identity?.Name ?? "";
            var departmentId = (string.IsNullOrEmpty(user.DepartmentId.ToString())) ? DEFAULT_DEPARTMENT_ID : user.DepartmentId.ToString();
            var departments = await _context.Departments.ToListAsync();
            string? departmentName = await _context.Departments.Where(d => d.Id == int.Parse(departmentId)).Select(d => d.Name).FirstOrDefaultAsync();

            var Notice = await _chatService.GetNoticeMessage();
            var personalMessages = await _chatService.GetMesagesByUserName(userName);
            var departmentMessages = await _chatService.GetNoticeMessageByDepartmentId(departmentId);
            ViewBag.Notice = Notice;
            ViewBag.personalMessages = personalMessages;
            ViewBag.departmentMessages = departmentMessages;
            ViewBag.Departments = departments;
            /* ViewBag.DepartmentId = departmentId;*/
            if (departmentName != null)
            {
                ViewBag.DepartmentName = departmentName;
            }
            return View("Index", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}