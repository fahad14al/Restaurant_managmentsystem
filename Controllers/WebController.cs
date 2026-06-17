using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.Models;
using ResturantApp.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ResturantApp.Controllers
{
    public class WebController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public WebController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            // If already logged in, redirect to appropriate dashboards
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction(nameof(AdminDashboard));
                }
                else if (User.IsInRole("Manager") || User.IsInRole("Kitchen") || User.IsInRole("Waiter"))
                {
                    return RedirectToAction(nameof(StaffDashboard));
                }
                else if (User.IsInRole("Customer"))
                {
                    // Check if they have an active session
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var activeSession = await _context.TableSessions
                        .Where(s => s.IsActive && s.ExpiryTime > DateTime.Now)
                        .OrderByDescending(s => s.StartTime)
                        .FirstOrDefaultAsync();

                    if (activeSession != null)
                    {
                        return RedirectToAction(nameof(CustomerMenu), new { tableId = activeSession.TableId });
                    }
                }
            }

            // Otherwise show landing page with QR scan simulator and login option
            var tables = await _context.Tables.ToListAsync();
            return View("~/Views/Home/Index.cshtml", tables);
        }

        // GET: /scan/{tableId}
        [HttpGet("scan/{tableId}")]
        public async Task<IActionResult> Scan(int tableId)
        {
            var table = await _context.Tables.FindAsync(tableId);
            if (table == null)
            {
                TempData["ErrorMessage"] = "Table not found.";
                return RedirectToAction(nameof(Index));
            }

            // Check if there is already an active session for this table
            var activeSession = await _context.TableSessions
                .FirstOrDefaultAsync(s => s.TableId == tableId && s.IsActive && s.ExpiryTime > DateTime.Now);

            if (activeSession != null)
            {
                // Sign out any current session
                await _signInManager.SignOutAsync();

                // Find guest user for this active session
                var guestEmail = $"guest_table{tableId}_{activeSession.SessionId.Substring(0, 8)}@restaurant.com";
                var guestUser = await _userManager.FindByEmailAsync(guestEmail);
                if (guestUser != null)
                {
                    await _signInManager.SignInAsync(guestUser, isPersistent: true);
                }
                else
                {
                    // If user was deleted but session exists, start a new one
                    activeSession.IsActive = false;
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Scan), new { tableId });
                }

                return RedirectToAction(nameof(CustomerMenu), new { tableId });
            }

            var sessionId = Guid.NewGuid().ToString();
            var now = DateTime.Now;
            var expiry = now.AddHours(1);

            // Create new Table Session
            var session = new TableSession
            {
                SessionId = sessionId,
                TableId = tableId,
                StartTime = now,
                ExpiryTime = expiry,
                IsActive = true,
                IsCancelled = false
            };

            // Create guest user
            var suffix = sessionId.Length > 8 ? sessionId.Substring(0, 8) : sessionId;
            var newGuestEmail = $"guest_table{tableId}_{suffix}@restaurant.com";
            var guest = new ApplicationUser
            {
                UserName = newGuestEmail,
                Email = newGuestEmail,
                FullName = $"Guest Table {tableId}",
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(guest, "GuestPassword123!");
            if (!createResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Failed to create guest user session: " + string.Join(", ", createResult.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            await _userManager.AddToRoleAsync(guest, "Customer");

            // Sign in guest
            await _signInManager.SignInAsync(guest, isPersistent: true);

            _context.TableSessions.Add(session);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(CustomerMenu), new { tableId });
        }

        // GET: /customer/menu
        [HttpGet("customer/menu")]
        public async Task<IActionResult> CustomerMenu([FromQuery] int? tableId)
        {
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("Customer"))
            {
                TempData["ErrorMessage"] = "Please scan a QR code to start a session first.";
                return RedirectToAction(nameof(Index));
            }

            // Find current active session
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var activeSession = await _context.TableSessions
                .Where(s => s.IsActive && s.ExpiryTime > DateTime.Now)
                .OrderByDescending(s => s.StartTime)
                .FirstOrDefaultAsync();

            if (activeSession == null)
            {
                await _signInManager.SignOutAsync();
                TempData["ErrorMessage"] = "Your dining session has expired or is invalid. Please scan the QR code again.";
                return RedirectToAction(nameof(Index));
            }

            if (tableId.HasValue && activeSession.TableId != tableId.Value)
            {
                // Mismatch, force use active session table
                return RedirectToAction(nameof(CustomerMenu), new { tableId = activeSession.TableId });
            }

            var table = await _context.Tables.FindAsync(activeSession.TableId);
            ViewBag.TableNumber = table?.TableNumber ?? $"Table {activeSession.TableId}";
            ViewBag.TableId = activeSession.TableId;
            ViewBag.SessionId = activeSession.SessionId;
            ViewBag.ExpiryTime = activeSession.ExpiryTime.ToString("o"); // ISO 8601

            return View("~/Views/Customer/Menu.cshtml");
        }

        // GET: /admin/dashboard
        [Authorize(Roles = "Admin")]
        [HttpGet("admin/dashboard")]
        public IActionResult AdminDashboard()
        {
            return View("~/Views/Admin/Dashboard.cshtml");
        }

        // GET: /staff/dashboard
        [Authorize(Roles = "Admin,Manager,Kitchen,Waiter")]
        [HttpGet("staff/dashboard")]
        public IActionResult StaffDashboard()
        {
            return View("~/Views/Staff/Dashboard.cshtml");
        }

        // GET: /account/login
        [HttpGet("account/login")]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/Account/Login.cshtml");
        }

        // GET: /account/register
        [HttpGet("account/register")]
        public IActionResult Register()
        {
            return RedirectToAction(nameof(Login));
        }
    }
}
