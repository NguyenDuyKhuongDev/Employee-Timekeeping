using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalPRN221.Controllers
{
    public partial class AccountController
    {
        [HttpGet]
        public async Task<IActionResult> Search(string searchTerm)
        {
            await LoadViewBag();
            if (string.IsNullOrEmpty(searchTerm)) return RedirectToAction("Index");
            listUser = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(_context.Users.Include(u => u.Position).Include(u => u.Department).Where(u => u.Name.Contains(searchTerm) || u.Department.Name.Contains(searchTerm) || u.Position.Name.Contains(searchTerm)));
            ViewBag.Users = listUser;
            return View("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Filter(int? department, string? gender, DateTime? startDate, int? minSalary)
        {
            await LoadViewBag();
            var query = _context.Users.Include(u => u.Position).Include(u => u.Department).AsQueryable();

            if (department != null)
                query = query.Where(u => u.Department.Id == department);
            if (!string.IsNullOrEmpty(gender))
            {
                bool isMale = gender == "true";
                query = query.Where(u => u.Gender == isMale);
            }

            /*   if (startDate.HasValue)
                   query = query.Where(u => u.Attendances.Any(a => a.CheckInTime.Date >= startDate.Value.Date));*/
            if (minSalary.HasValue)
                query = query.Where(u => u.Payrolls.Any(p => p.FineSalary >= minSalary.Value));

            listUser = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(query);
            ViewBag.Users = listUser;
            return View("Index");
        }

        private async Task LoadViewBag()
        {
            var departments = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(_context.Departments);
            ViewBag.Departments = new SelectList(departments, "Id", "Name");
            //avatar
            var avatars = await _avatarServices.LoadAllAvatarAsync();
            ViewBag.avatarData = avatars.Select(avatar => avatar.AvatarURL).ToList();
            ViewBag.DefaultAvatar = await _avatarServices.GetAvatarByImageIDAsync(DEFAULT_AVATAR_ID);
             ;
        }
    }
}