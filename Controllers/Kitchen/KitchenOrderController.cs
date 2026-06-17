using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.Order;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Kitchen
{
    [Authorize(Roles = "Kitchen,Admin")]
    [ApiController]
    [Route("api/kitchen/orders")]
    public class KitchenOrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KitchenOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/kitchen/orders/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveOrders()
        {
            // Kitchen is interested in orders that are Pending (newly placed) or Preparing (being cooked)
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                .Where(o => o.Status == "Pending" || o.Status == "Preparing")
                .OrderBy(o => o.OrderDate)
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

        // POST: api/kitchen/orders/5/status
        [HttpPost("{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromQuery] string status)
        {
            var allowedStatuses = new[] { "Preparing", "Ready", "Cancelled" };
            if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Invalid kitchen status update. Allowed updates: Preparing, Ready, Cancelled." });
            }

            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound(new { message = "Order not found." });
            }

            // A kitchen staff cannot update an order that is already served, completed, or cancelled
            if (order.Status == "Served" || order.Status == "Completed" || order.Status == "Delivered" || order.Status == "Cancelled")
            {
                return BadRequest(new { message = $"Cannot update order from final status '{order.Status}'." });
            }

            // Set state
            if (status.Equals("Preparing", StringComparison.OrdinalIgnoreCase))
            {
                order.Status = "Preparing";
            }
            else if (status.Equals("Ready", StringComparison.OrdinalIgnoreCase))
            {
                order.Status = "Ready"; // Ready to deliver
            }
            else if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                order.Status = "Cancelled"; // Cancelled because it cannot be prepared today
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Order status updated to {order.Status}.",
                orderId = order.Id,
                status = order.Status
            });
        }
    }
}
