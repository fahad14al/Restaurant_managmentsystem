using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Waiter
{
    [Authorize(Roles = "Waiter,Admin")]
    [ApiController]
    [Route("api/waiter/dashboard")]
    public class WaiterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WaiterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/waiter/dashboard/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var readyToServeCount = await _context.Orders.CountAsync(o => o.Status == "Ready");
            var pendingOrdersCount = await _context.Orders.CountAsync(o => o.Status == "Pending");

            return Ok(new
            {
                ReadyToServeCount = readyToServeCount,
                NewPlacedOrdersCount = pendingOrdersCount
            });
        }
    }
}
