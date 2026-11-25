using BeanSceneReservationSystem.Areas.Admin.ViewModels;
using BeanSceneReservationSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeanSceneReservationSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Display all users and their available roles.
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var allRoles = await _roleManager.Roles.ToListAsync();

            var userList = new List<AdminViewModels.EditUserRolesViewModel>();

            foreach (var user in users)
            {
                var userRoles = await _userManager.GetRolesAsync(user);

                var model = new AdminViewModels.EditUserRolesViewModel
                {
                    UserId = user.Id,
                    Email = user.Email ?? string.Empty,

                    Roles = allRoles.Select(role =>
                        new AdminViewModels.RoleCheckBox
                        {
                            RoleName = role.Name!,
                            IsSelected = userRoles.Contains(role.Name!)
                        }).ToList()
                };

                userList.Add(model);
            }

            return View(userList);
        }

        // Save the selected roles for a user.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            AdminViewModels.EditUserRolesViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
            {
                return NotFound();
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            // Remove the user's existing roles.
            var removeResult = await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
            {
                ModelState.AddModelError("", "Could not remove existing roles.");
                return View(new List<AdminViewModels.EditUserRolesViewModel>());
            }

            // Get the roles selected by the Admin.
            var selectedRoles = model.Roles
                .Where(role => role.IsSelected)
                .Select(role => role.RoleName)
                .ToList();

            // Assign the selected roles.
            var addResult = await _userManager.AddToRolesAsync(
                user, selectedRoles);

            if (!addResult.Succeeded)
            {
                ModelState.AddModelError("", "Could not assign the selected roles.");
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "User roles updated successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
