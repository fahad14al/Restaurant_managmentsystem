using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/dashboard/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var totalSales = await _context.Payments.SumAsync(p => p.Amount);
            var totalOrdersCount = await _context.Orders.CountAsync();
            var activeSessionsCount = await _context.TableSessions
                .CountAsync(s => s.IsActive && s.ExpiryTime > DateTime.Now);

            // Order status breakdown
            var ordersByStatus = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(g => g.Status, g => g.Count);

            // Populate all expected statuses with 0 if they don't exist
            var expectedStatuses = new[] { "Pending", "Preparing", "Ready", "Served", "Delivered", "Completed", "Cancelled" };
            var statusSummary = expectedStatuses.ToDictionary(
                status => status,
                status => ordersByStatus.ContainsKey(status) ? ordersByStatus[status] : 0
            );

            // Top-selling items (by quantity ordered)
            var topItems = await _context.OrderDetails
                .Include(od => od.MenuItem)
                .Where(od => od.MenuItem != null)
                .GroupBy(od => new { od.MenuItemId, Name = od.MenuItem!.Name, Price = od.MenuItem!.Price })
                .Select(g => new
                {
                    MenuItemId = g.Key.MenuItemId,
                    ItemName = g.Key.Name ?? "Unknown Item",
                    Price = g.Key.Price,
                    TotalQuantity = g.Sum(od => od.Quantity),
                    TotalRevenue = g.Sum(od => od.Quantity * od.Price)
                })
                .OrderByDescending(g => g.TotalQuantity)
                .Take(5)
                .ToListAsync();

            // Table occupancy overview
            var tablesSummary = await _context.Tables
                .Select(t => new
                {
                    t.Id,
                    t.TableNumber,
                    HasActiveSession = _context.TableSessions.Any(s => s.TableId == t.Id && s.IsActive && s.ExpiryTime > DateTime.Now),
                    ActiveSessionId = _context.TableSessions
                        .Where(s => s.TableId == t.Id && s.IsActive && s.ExpiryTime > DateTime.Now)
                        .Select(s => s.SessionId)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var occupiedTablesCount = tablesSummary.Count(t => t.HasActiveSession);
            var totalTablesCount = tablesSummary.Count;

            return Ok(new
            {
                TotalSales = totalSales,
                TotalOrders = totalOrdersCount,
                ActiveSessions = activeSessionsCount,
                OrderStatusSummary = statusSummary,
                TopSellingItems = topItems,
                TableStatus = new
                {
                    TotalTables = totalTablesCount,
                    OccupiedTables = occupiedTablesCount,
                    AvailableTables = totalTablesCount - occupiedTablesCount,
                    TablesDetail = tablesSummary
                }
            });
        }

        // GET: api/admin/dashboard/orders
        [HttpGet("orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    OrderId = o.Id,
                    TableId = o.TableId,
                    TableNumber = _context.Tables.Where(t => t.Id == o.TableId).Select(t => t.TableNumber).FirstOrDefault() ?? $"Table {o.TableId}",
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    Items = o.OrderDetails.Select(od => new
                    {
                        MenuItemName = od.MenuItem != null ? od.MenuItem.Name : "Unknown Item",
                        Quantity = od.Quantity,
                        Price = od.Price
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }
    }
}
