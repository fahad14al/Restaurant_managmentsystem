using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.Order;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Waiter
{
    [Authorize(Roles = "Waiter,Admin")]
    [ApiController]
    [Route("api/waiter/orders")]
    public class TableOrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TableOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/waiter/orders/pending-and-ready
        [HttpGet("pending-and-ready")]
        public async Task<IActionResult> GetPendingAndReadyOrders()
        {
            // Waiter is interested in newly placed orders ("Pending") and cooked orders ready to be served ("Ready")
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                .Where(o => o.Status == "Pending" || o.Status == "Ready")
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDto
                {
                    OrderId = o.Id,
                    TableId = o.TableId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    Items = o.OrderDetails.Select(od => new OrderDetailDto
                    {
                        MenuItemName = od.MenuItem != null ? od.MenuItem.Name : "Unknown Item",
                        Quantity = od.Quantity,
                        Price = od.Price
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }

        // POST: api/waiter/orders/5/deliver
        [HttpPost("{orderId}/deliver")]
        public async Task<IActionResult> DeliverOrder(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
            {
                return NotFound(new { message = "Order not found." });
            }

            if (order.Status != "Ready")
            {
                return BadRequest(new { message = $"Cannot deliver order in status '{order.Status}'. It must be 'Ready' first." });
            }

            if (order.Payment != null)
            {
                order.Status = "Completed";
            }
            else
            {
                order.Status = "Served";
            }
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Order served successfully.",
                orderId = order.Id,
                status = order.Status
            });
        }
    }
}
