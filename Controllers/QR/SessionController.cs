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

namespace ResturantApp.Controllers.QR
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public SessionController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: api/session/start?tableId=5
        [HttpGet("start")]
        public async Task<IActionResult> StartSession([FromQuery] int tableId)
        {
            var table = await _context.Tables.FindAsync(tableId);
            if (table == null)
            {
                return NotFound(new { message = "Table not found." });
            }

            // Check if there is already an active session for this table
            var activeSession = await _context.TableSessions
                .FirstOrDefaultAsync(s => s.TableId == tableId && s.IsActive && s.ExpiryTime > DateTime.Now);

            if (activeSession != null)
            {
                // Retrieve the guest user associated with this session (if possible) or generate a new login
                // For simplicity, we keep using the active session and re-authenticate or just return it
                return Ok(new
                {
                    message = "Active session already exists for this table.",
                    sessionId = activeSession.SessionId,
                    tableId = activeSession.TableId,
                    expiryTime = activeSession.ExpiryTime
                });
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

            // Programmatically create a guest user for this session
            var guestEmail = $"guest_table{tableId}_{sessionId.Substring(0, 8)}@restaurant.com";
            var guestUser = new ApplicationUser
            {
                UserName = guestEmail,
                Email = guestEmail,
                FullName = $"Guest Table {tableId}",
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(guestUser, "GuestPassword123!");
            if (!createResult.Succeeded)
            {
                return BadRequest(new { message = "Failed to create guest user.", errors = createResult.Errors });
            }

            await _userManager.AddToRoleAsync(guestUser, "Customer");

            // Automatically sign in the guest customer
            await _signInManager.SignInAsync(guestUser, isPersistent: true);

            _context.TableSessions.Add(session);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Session started successfully.",
                sessionId = sessionId,
                tableId = tableId,
                expiryTime = expiry,
                guestUserId = guestUser.Id,
                guestEmail = guestEmail
            });
        }

        // POST: api/session/cancel
        [HttpPost("cancel")]
        public async Task<IActionResult> CancelSession([FromBody] string sessionId)
        {
            var session = await _context.TableSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);

            if (session == null)
            {
                return NotFound(new { message = "Session not found." });
            }

            if (!session.IsActive)
            {
                return BadRequest(new { message = "Session is already inactive." });
            }

            // Check if 20 minutes have passed since the session started
            var elapsedMinutes = (DateTime.Now - session.StartTime).TotalMinutes;
            if (elapsedMinutes > 20)
            {
                return BadRequest(new { message = "Session can only be cancelled within the first 20 minutes." });
            }

            // Determine who is cancelling
            string cancelledBy = "Customer";
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin")) cancelledBy = "Admin";
                else if (User.IsInRole("Waiter")) cancelledBy = "Waiter";
                else if (User.IsInRole("Manager")) cancelledBy = "Manager";
            }

            session.IsActive = false;
            session.IsCancelled = true;
            session.CancelledBy = cancelledBy;

            // Cancel any orders under this session that are still Pending
            var pendingOrders = await _context.Orders
                .Where(o => o.TableSessionId == session.Id && o.Status == "Pending")
                .ToListAsync();

            foreach (var order in pendingOrders)
            {
                order.Status = "Cancelled";
            }

            await _context.SaveChangesAsync();
            await _signInManager.SignOutAsync(); // Sign out customer if they cancelled

            return Ok(new { message = "Session and pending orders cancelled successfully." });
        }
    }
}
