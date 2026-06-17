using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.Payment;
using ResturantApp.Models;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Manager
{
    [Authorize(Roles = "Manager,Admin")]
    [ApiController]
    [Route("api/manager/payments")]
    public class PaymentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/manager/payments/unpaid
        [HttpGet("unpaid")]
        public async Task<IActionResult> GetUnpaidOrders()
        {
            // Managers manage payments for delivered orders that don't have a payment record yet
            var unpaidOrders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                .Include(o => o.Payment)
                .Where(o => (o.Status == "Preparing" || o.Status == "Ready" || o.Status == "Served" || o.Status == "Delivered") && o.Payment == null)
                .OrderBy(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.TableId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    Items = o.OrderDetails.Select(od => new
                    {
                        MenuItemName = od.MenuItem != null ? od.MenuItem.Name : "Unknown Item",
                        od.Quantity,
                        od.Price
                    })
                })
                .ToListAsync();

            return Ok(unpaidOrders);
        }

        // POST: api/manager/payments/process
        [HttpPost("process")]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId);

            if (order == null)
            {
                return NotFound(new { message = "Order not found." });
            }

            if (order.Payment != null)
            {
                return BadRequest(new { message = "Payment has already been processed for this order." });
            }

            var allowedStatuses = new[] { "Preparing", "Ready", "Served", "Delivered" };
            if (!allowedStatuses.Contains(order.Status))
            {
                return BadRequest(new { message = $"Cannot process payment for an order in status '{order.Status}'. Order must be confirmed by kitchen first." });
            }

            // Create payment
            var payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount > 0 ? dto.Amount : order.TotalAmount,
                PaymentMethod = string.IsNullOrEmpty(dto.PaymentMethod) ? "Cash on Delivery" : dto.PaymentMethod,
                PaymentDate = DateTime.Now
            };

            _context.Payments.Add(payment);
            
            // Mark order as complete if it has already been served/delivered
            if (order.Status == "Served" || order.Status == "Delivered")
            {
                order.Status = "Completed";
            }
            // Otherwise, keep status as Preparing or Ready so the kitchen and waiters can complete their flow.
            await _context.SaveChangesAsync();

            // Generate Payment Slip
            var receipt = GeneratePaymentSlip(order, payment);

            return Ok(new
            {
                message = "Payment processed successfully.",
                paymentId = payment.Id,
                orderId = order.Id,
                totalAmount = order.TotalAmount,
                paymentSlip = receipt
            });
        }

        private string GeneratePaymentSlip(Order order, Payment payment)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=========================================");
            sb.AppendLine("            RESTAURANT RECEIPT           ");
            sb.AppendLine("=========================================");
            sb.AppendLine($"Receipt Date: {payment.PaymentDate:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Order ID:     {order.Id}");
            sb.AppendLine($"Table ID:     {order.TableId}");
            sb.AppendLine($"Payment Type: {payment.PaymentMethod}");
            sb.AppendLine("-----------------------------------------");
            sb.AppendLine(string.Format("{0,-20} {1,5} {2,12}", "Item Name", "Qty", "Price"));
            sb.AppendLine("-----------------------------------------");

            foreach (var detail in order.OrderDetails)
            {
                var itemName = detail.MenuItem != null ? detail.MenuItem.Name : "Unknown Item";
                if (itemName.Length > 20)
                {
                    itemName = itemName.Substring(0, 17) + "...";
                }
                var subtotal = detail.Quantity * detail.Price;
                sb.AppendLine(string.Format("{0,-20} {1,5} {2,12:F2}", itemName, detail.Quantity, subtotal));
            }

            sb.AppendLine("-----------------------------------------");
            sb.AppendLine(string.Format("{0,-26} {1,12:F2}", "Total Amount:", order.TotalAmount));
            sb.AppendLine(string.Format("{0,-26} {1,12:F2}", "Amount Paid:", payment.Amount));
            sb.AppendLine(string.Format("{0,-26} {1,12:F2}", "Change:", payment.Amount - order.TotalAmount));
            sb.AppendLine("=========================================");
            sb.AppendLine("       Thank you for dining with us!     ");
            sb.AppendLine("=========================================");

            return sb.ToString();
        }
    }
}
