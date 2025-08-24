using EmpManager.MongoDB.model;
using EmpManager.MongoDB.Service;
using FinalPRN221.Models;
using FinalPRN221.Models.ViewModel;
using FinalPRN221.UnSplash;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System.Linq;

namespace FinalPRN221.Controllers
{
    public partial class AccountController : Controller
    {
        private UserManager<ApplicationUser> _userManager;
        private ApplicationDBContext _context;
        private const string DEFAULT_AVATAR_ID = "67d2afddbccf91ce6b2515e3";
        private IAvatarServices _avatarServices;
        private List<ApplicationUser> listUser;
        private const int ADMIN_POSITION_ID = 2;
        private IUnSplashService _unSplashService;

        public AccountController(UserManager<ApplicationUser> userManager, ApplicationDBContext context, IAvatarServices avatarServices, IUnSplashService unSplashService)
        {
            _context = context;
            _userManager = userManager;
            _avatarServices = avatarServices;
            _unSplashService = unSplashService;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            await LoadViewBag();
            listUser = _userManager.Users
.Include(u => u.Department)
.Include(u => u.Position).ToList();
            ViewBag.Users = listUser;
            ViewBag.UnsplashAvatarURLs = _unSplashService.SearchAvatarsAsync();
            ViewBag.DictionaryUserUrl = await LoadAllUserAvatarUrlAsync(listUser);
            return View("Index");
        }

        public async Task<IActionResult> IndexEmployee(string id)
        {
            await LoadViewBag();
            listUser = _userManager.Users
.Include(u => u.Department)
.Include(u => u.Position)
.Where(u => u.Id == id)
.ToList();
            ViewBag.Users = listUser;
            ViewBag.UnsplashAvatarURLs = await _unSplashService.SearchAvatarsAsync();
            ViewBag.DictionaryUserUrl = await LoadAllUserAvatarUrlAsync(listUser);

            return View("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                Console.WriteLine($"User with ID {id} not found!");
                return NotFound();
            }
            //đoan code này lỗi do 2 hàm bất đồng bộ được đặt trong 2 dòng code đồng bộ , dẫn tới việc
            // không cái nào chờ nhau mà chúng tranh giành datareader để truy vấn , trong khi  1 dbcontext
            //chỉ có 1 datareader => lỗi
            /* ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "ID", "Name"); ViewBag.Positions = new SelectList(await _context.Positions.ToListAsync(), "ID", "Name");*/
            var departments = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(_context.Departments);
            var positions = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(_context.Positions);
            ViewBag.Departments = new SelectList(departments ?? new List<Department>(), "Id", "Name");
            ViewBag.Positions = new SelectList(positions ?? new List<Position>(), "Id", "Name");
            AccountEditVM accountVM = new AccountEditVM()
            {
                ID = user.Id,
                Name = user.Name,
                DateOfBirth = user.Dob,
                Address = user.Address,
                Gender = user.Gender,
                DepartmentID = user.DepartmentId,
                PositionID = user.PositionId,
                StartDate = user.StartDate
            };
            return View("Edit", accountVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AccountEditVM accountVM)
        {
            bool isAdmin = await ContainRole(await _userManager.FindByIdAsync(accountVM.ID), "Admin");
            if (!ModelState.IsValid)
            {
                var departments = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(_context.Departments);
                var positions = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(_context.Positions);
                ViewBag.Departments = new SelectList(departments ?? new List<Department>(), "Id", "Name");
                ViewBag.Positions = new SelectList(positions ?? new List<Position>(), "Id", "Name");
                return View("Edit", accountVM);
            }
            if (string.IsNullOrEmpty(accountVM.ID)) return NotFound();

            var user = await _userManager.FindByIdAsync(accountVM.ID);
            if (user == null) return NotFound();
            user.Name = accountVM.Name;
            user.Dob = accountVM.DateOfBirth;
            user.Address = accountVM.Address;
            user.Gender = accountVM.Gender;
            user.DepartmentId = accountVM.DepartmentID;
            user.PositionId = accountVM.PositionID;
            user.StartDate = accountVM.StartDate;
            await EditRole(user, (int)accountVM.PositionID);
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View("Edit", accountVM);
            }
            if (await ContainRole(user, "Admin")) return RedirectToAction("Index");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Create");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(AccountCreateVM accCreateVM)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", accCreateVM);
            }
            var user = CreateUser();
            user.Email = accCreateVM.Email;
            user.NormalizedEmail = accCreateVM.Email.ToUpper();
            user.UserName = accCreateVM.Email;
            user.NormalizedUserName = accCreateVM.Email.ToUpper();
            var result = await _userManager.CreateAsync(user, accCreateVM.Password);
            if (result.Succeeded)
            {
                if (await ContainRole(user, "Admin")) return RedirectToAction("Index");
                return RedirectToAction("Index", "Home");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View("Create", accCreateVM);
        }

        private ApplicationUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ApplicationUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                    $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            bool isAdmin = await ContainRole(user, "Admin");

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                if (isAdmin) return RedirectToAction("Index");
                return RedirectToAction("Index", "Home");
            }
            foreach (var err in result.Errors)
            {
                ModelState.AddModelError("", err.Description);
            }
            if (isAdmin) return RedirectToAction("Index");
            return RedirectToAction("Index", "Home");
        }

        public async Task EditRole(ApplicationUser user, int PositionId)
        {
            if (user == null) return;
            bool isEmployee = await ContainRole(user, "Employee");
            bool isAdmin = await ContainRole(user, "Admin");
            if (PositionId == ADMIN_POSITION_ID && isEmployee)
            {
                await _userManager.RemoveFromRoleAsync(user, "Employee");
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            if (PositionId != ADMIN_POSITION_ID && isAdmin)
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
                await _userManager.AddToRoleAsync(user, "Employee");
            }
        }
    }
}