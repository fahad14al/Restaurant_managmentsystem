using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.Order;
using ResturantApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Customer
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        }

        // POST: api/order
        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid || dto.Items == null || !dto.Items.Any())
            {
                return BadRequest(new { message = "Invalid order items." });
            }

            var userId = GetUserId();

            // Verify active table session exists
            var activeSession = await _context.TableSessions
                .FirstOrDefaultAsync(s => s.TableId == dto.TableId && s.IsActive && s.ExpiryTime > DateTime.Now);

            if (activeSession == null)
            {
                return BadRequest(new { message = "No active session found for this table. Please scan the QR code first." });
            }

            var orderDetails = new List<OrderDetail>();
            decimal totalAmount = 0;

            foreach (var itemDto in dto.Items)
            {
                var menuItem = await _context.MenuItems.FindAsync(itemDto.MenuItemId);
                if (menuItem == null)
                {
                    return NotFound(new { message = $"Menu item ID {itemDto.MenuItemId} not found." });
                }

                if (!menuItem.IsAvailable)
                {
                    return BadRequest(new { message = $"Menu item '{menuItem.Name}' is currently unavailable." });
                }

                var subTotal = menuItem.Price * itemDto.Quantity;
                totalAmount += subTotal;

                orderDetails.Add(new OrderDetail
                {
                    MenuItemId = itemDto.MenuItemId,
                    Quantity = itemDto.Quantity,
                    Price = menuItem.Price
                });
            }

            var order = new Order
            {
                UserId = userId,
                TableId = dto.TableId,
                TableSessionId = activeSession.Id,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                Status = "Pending", // Statuses: Pending, Preparing, Ready, Delivered, Cancelled
                OrderDetails = orderDetails
            };

            _context.Orders.Add(order);

            // Clear the user's cart
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null && cart.CartItems != null && cart.CartItems.Any())
            {
                _context.CartItems.RemoveRange(cart.CartItems);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Order placed successfully.",
                orderId = order.Id,
                totalAmount = order.TotalAmount,
                status = order.Status
            });
        }

        // GET: api/order
        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = GetUserId();
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                .Where(o => o.UserId == userId)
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

        // GET: api/order/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var userId = GetUserId();
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound(new { message = "Order not found." });
            }

            var dto = new OrderDto
            {
                OrderId = order.Id,
                TableId = order.TableId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                Items = order.OrderDetails.Select(od => new OrderDetailDto
                {
                    MenuItemName = od.MenuItem != null ? od.MenuItem.Name : "Unknown Item",
                    Quantity = od.Quantity,
                    Price = od.Price
                }).ToList()
            };

            return Ok(dto);
        }

        // POST: api/order/cancel/5
        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = GetUserId();
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound(new { message = "Order not found." });
            }

            if (order.Status == "Cancelled")
            {
                return BadRequest(new { message = "Order is already cancelled." });
            }

            // Check if 20 minutes have passed since placing the order
            var elapsedMinutes = (DateTime.Now - order.OrderDate).TotalMinutes;
            if (elapsedMinutes > 20)
            {
                return BadRequest(new { message = "Orders can only be cancelled within the first 20 minutes." });
            }

            // If the order has already been served or prepared, it can't be cancelled
            if (order.Status == "Served" || order.Status == "Completed" || order.Status == "Delivered" || order.Status == "Ready")
            {
                return BadRequest(new { message = $"Cannot cancel order in status '{order.Status}'." });
            }

            order.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Order cancelled successfully.", orderId = order.Id });
        }
    }
}
