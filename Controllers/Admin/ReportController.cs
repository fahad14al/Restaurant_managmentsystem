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
    [Route("api/admin/reports")]
    public class ReportController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/reports/sales?startDate=2026-06-01&endDate=2026-06-30
        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = _context.Payments
                .Include(p => p.Order)
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(p => p.PaymentDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                // Ensure date range covers the whole end day
                var endOfDate = endDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(p => p.PaymentDate <= endOfDate);
            }

            var payments = await query
                .OrderByDescending(p => p.PaymentDate)
                .Select(p => new
                {
                    p.Id,
                    p.OrderId,
                    p.Amount,
                    p.PaymentMethod,
                    p.PaymentDate,
                    TableId = p.Order != null ? p.Order.TableId : 0
                })
                .ToListAsync();

            var totalRevenue = payments.Sum(p => p.Amount);
            var averagePayment = payments.Any() ? payments.Average(p => p.Amount) : 0;
            var paymentCount = payments.Count;

            return Ok(new
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalRevenue = totalRevenue,
                AverageOrderValue = averagePayment,
                PaymentCount = paymentCount,
                Payments = payments
            });
        }

        // GET: api/admin/reports/menu-items
        [HttpGet("menu-items")]
        public async Task<IActionResult> GetMenuItemReport()
        {
            var report = await _context.MenuItems
                .Include(m => m.Category)
                .Select(m => new
                {
                    m.Id,
                    m.Name,
                    Category = m.Category != null ? m.Category.Name : "Uncategorized",
                    Price = m.Price,
                    IsAvailable = m.IsAvailable,
                    TotalOrdersCount = _context.OrderDetails.Where(od => od.MenuItemId == m.Id).Count(),
                    TotalQuantitySold = _context.OrderDetails.Where(od => od.MenuItemId == m.Id).Sum(od => (int?)od.Quantity) ?? 0,
                    TotalRevenueGenerated = _context.OrderDetails.Where(od => od.MenuItemId == m.Id).Sum(od => (decimal?)(od.Quantity * od.Price)) ?? 0
                })
                .OrderByDescending(r => r.TotalQuantitySold)
                .ToListAsync();

            return Ok(report);
        }
    }
}
