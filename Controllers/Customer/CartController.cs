using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.Cart;
using ResturantApp.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Customer
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        }

        // GET: api/cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetUserId();
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.MenuItem)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                // Create a cart if it doesn't exist
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var itemsDto = cart.CartItems?.Select(ci => new CartItemDto
            {
                MenuItemId = ci.MenuItemId,
                MenuItemName = ci.MenuItem != null ? ci.MenuItem.Name : "Unknown Item",
                Price = ci.MenuItem != null ? ci.MenuItem.Price : 0,
                Quantity = ci.Quantity,
                SubTotal = ci.Quantity * (ci.MenuItem != null ? ci.MenuItem.Price : 0)
            }).ToList() ?? new List<CartItemDto>();

            var totalAmount = itemsDto.Sum(i => i.SubTotal);

            var cartDto = new CartDto
            {
                TableId = 0, // Frontend can inject table context if needed or get from session
                Items = itemsDto,
                TotalAmount = totalAmount
            };

            return Ok(cartDto);
        }

        // POST: api/cart/add
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var menuItem = await _context.MenuItems.FindAsync(dto.MenuItemId);
            if (menuItem == null)
            {
                return NotFound(new { message = "Menu item not found." });
            }

            if (!menuItem.IsAvailable)
            {
                return BadRequest(new { message = "Menu item is currently unavailable." });
            }

            var userId = GetUserId();
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            if (cart.CartItems == null)
            {
                cart.CartItems = new List<CartItem>();
            }

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.MenuItemId == dto.MenuItemId);
            if (cartItem != null)
            {
                cartItem.Quantity += dto.Quantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    MenuItemId = dto.MenuItemId,
                    Quantity = dto.Quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Item added to cart successfully." });
        }

        // PUT: api/cart/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateQuantity([FromBody] AddToCartDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserId();
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return NotFound(new { message = "Cart not found." });
            }

            var cartItem = cart.CartItems?.FirstOrDefault(ci => ci.MenuItemId == dto.MenuItemId);
            if (cartItem == null)
            {
                return NotFound(new { message = "Item not found in cart." });
            }

            if (dto.Quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = dto.Quantity;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Cart updated successfully." });
        }

        // DELETE: api/cart/remove/5
        [HttpDelete("remove/{menuItemId}")]
        public async Task<IActionResult> RemoveFromCart(int menuItemId)
        {
            var userId = GetUserId();
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return NotFound(new { message = "Cart not found." });
            }

            var cartItem = cart.CartItems?.FirstOrDefault(ci => ci.MenuItemId == menuItemId);
            if (cartItem == null)
            {
                return NotFound(new { message = "Item not found in cart." });
            }

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Item removed from cart." });
        }

        // DELETE: api/cart/clear
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetUserId();
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return NotFound(new { message = "Cart not found." });
            }

            if (cart.CartItems != null && cart.CartItems.Any())
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Cart cleared." });
        }
    }
}
