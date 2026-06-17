using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Kitchen
{
    [Authorize(Roles = "Kitchen,Admin")]
    [ApiController]
    [Route("api/kitchen/dashboard")]
    public class KitchenController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KitchenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/kitchen/dashboard/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var pendingCount = await _context.Orders.CountAsync(o => o.Status == "Pending");
            var preparingCount = await _context.Orders.CountAsync(o => o.Status == "Preparing");

            return Ok(new
            {
                PendingOrdersCount = pendingCount,
                PreparingOrdersCount = preparingCount,
                QueueSeverity = (pendingCount + preparingCount) switch
                {
                    0 => "Empty",
                    var n when n <= 3 => "Low",
                    var n when n <= 7 => "Moderate",
                    _ => "High"
                }
            });
        }
    }
}
