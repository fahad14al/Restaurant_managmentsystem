using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.Category;
using RestaurantOrderingSystem.DTOs.MenuItem;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Customer
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MenuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/menu/categories
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/menu/items
        [HttpGet("items")]
        public async Task<IActionResult> GetMenuItems([FromQuery] int? categoryId)
        {
            var query = _context.MenuItems
                .Include(m => m.Category)
                .Where(m => m.IsAvailable);

            if (categoryId.HasValue)
            {
                query = query.Where(m => m.CategoryId == categoryId.Value);
            }

            var items = await query
                .Select(m => new MenuItemDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    Price = m.Price,
                    ImageUrl = m.ImageUrl,
                    CategoryName = m.Category != null ? m.Category.Name : "Uncategorized",
                    IsAvailable = m.IsAvailable
                })
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/menu/items/5
        [HttpGet("items/{id}")]
        public async Task<IActionResult> GetMenuItem(int id)
        {
            var item = await _context.MenuItems
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null)
            {
                return NotFound(new { message = "Menu item not found." });
            }

            var dto = new MenuItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                ImageUrl = item.ImageUrl,
                CategoryName = item.Category != null ? item.Category.Name : "Uncategorized",
                IsAvailable = item.IsAvailable
            };

            return Ok(dto);
        }
    }
}
