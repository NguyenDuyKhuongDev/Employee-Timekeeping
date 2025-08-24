using EmpManager.MongoDB.model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalPRN221.Controllers
{
    public partial class AccountController
    {
        [HttpPost]
        public async Task<IActionResult> UploadAvatarUrlAsync(string userId, string avatarURL)
        {
            if (string.IsNullOrEmpty(avatarURL))
            {
                TempData["Error"] = "avatarURL is null or empty";
                return RedirectToAction("Index");
            }
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                TempData["Error"] = "User of avatar not found";
                return RedirectToAction("Index");
            }
            string error = await _avatarServices.UploadAvatarAsync(
                new UserAvatar
                {
                    UserID = user.Id,
                    AvatarURL = avatarURL
                });
            if (!string.IsNullOrEmpty(error))
            {
                TempData["Error"] = error;
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index"); // Chuyển hướng sau khi upload thành công
        }
        public async Task<List<string?>> LoadAvatarUserAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return null;
            var avatar = await _avatarServices.LoadAvatarAsync(userId);
            if (avatar == null) return null;
            List<string?> result = new List<string?>();

            result.Add(avatar.AvatarURL);
            return result;

        }

        public async Task<Dictionary<string, string>?> LoadAllUserAvatarUrlAsync(List<ApplicationUser> listUser)
        {
            var allAvatarInDB = await _avatarServices.LoadAllAvatarAsync();
            if (allAvatarInDB == null) return null;
            var userIds = listUser.Select(user => user.Id).ToList();
            var userAvatars = allAvatarInDB.Where(a => userIds.Contains(a.UserID)).ToList();
            if (userAvatars == null) return null;
            var dictionary = userAvatars.ToDictionary(a => a.UserID, a => a.AvatarURL);
            return dictionary;
        }
        public async Task<bool> ContainRole(ApplicationUser user, string Role)
        {
            if (Role == null) return false;
            if (user == null) return false;
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains(Role)) return true;
            return false;
        }

    }


}
