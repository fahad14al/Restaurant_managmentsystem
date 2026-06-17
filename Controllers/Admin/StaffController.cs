using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturantApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/users")]
    public class StaffController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public StaffController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: api/admin/users/staff
        [HttpGet("staff")]
        public async Task<IActionResult> GetStaff()
        {
            var staffList = new List<object>();
            var roles = new[] { "Admin", "Manager", "Kitchen", "Waiter" };

            foreach (var roleName in roles)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
                foreach (var user in usersInRole)
                {
                    if (!staffList.Any(u => ((dynamic)u).Id == user.Id))
                    {
                        staffList.Add(new
                        {
                            user.Id,
                            user.FullName,
                            user.Email,
                            user.PhoneNumber,
                            Role = roleName
                        });
                    }
                }
            }

            return Ok(staffList);
        }

        // GET: api/admin/users/customers
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _userManager.GetUsersInRoleAsync("Customer");
            var result = customers.Select(c => new
            {
                c.Id,
                c.FullName,
                c.Email,
                c.PhoneNumber,
                c.Address
            }).ToList();

            return Ok(result);
        }

        // DELETE: api/admin/users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null && currentUser.Id == id)
            {
                return BadRequest(new { message = "You cannot delete your own admin account." });
            }

            var userToDelete = await _userManager.FindByIdAsync(id);
            if (userToDelete == null)
            {
                return NotFound(new { message = "User not found." });
            }

            // Remove user roles first
            var roles = await _userManager.GetRolesAsync(userToDelete);
            if (roles.Any())
            {
                await _userManager.RemoveFromRolesAsync(userToDelete, roles);
            }

            // Delete user
            var result = await _userManager.DeleteAsync(userToDelete);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Failed to delete user.", errors = result.Errors });
            }

            return Ok(new { message = "User deleted successfully." });
        }
    }
}
