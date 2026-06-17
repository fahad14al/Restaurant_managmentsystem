using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.MenuItem;
using ResturantApp.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/menuitems")]
    public class MenuItemController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MenuItemController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/admin/menuitems
        [HttpGet]
        public async Task<IActionResult> GetMenuItems()
        {
            var items = await _context.MenuItems
                .Include(m => m.Category)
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

        // GET: api/admin/menuitems/5
        [HttpGet("{id}")]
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

        // POST: api/admin/menuitems
        [HttpPost]
        public async Task<IActionResult> CreateMenuItem([FromForm] CreateMenuItemDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await _context.Categories.FindAsync(dto.CategoryId);
            if (category == null)
            {
                return BadRequest(new { message = "Invalid category ID." });
            }

            string? imageUrl = null;
            if (dto.Image != null && dto.Image.Length > 0)
            {
                // Save image to wwwroot/images/menu-items
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "menu-items");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(dto.Image.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(fileStream);
                }

                imageUrl = $"/images/menu-items/{uniqueFileName}";
            }

            var item = new MenuItem
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = imageUrl,
                CategoryId = dto.CategoryId,
                IsAvailable = true
            };

            _context.MenuItems.Add(item);
            await _context.SaveChangesAsync();

            var resultDto = new MenuItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                ImageUrl = item.ImageUrl,
                CategoryName = category.Name,
                IsAvailable = item.IsAvailable
            };

            return CreatedAtAction(nameof(GetMenuItem), new { id = item.Id }, resultDto);
        }

        // PUT: api/admin/menuitems/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenuItem(int id, [FromForm] UpdateMenuItemDto dto, IFormFile? image)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var item = await _context.MenuItems.FindAsync(id);
            if (item == null)
            {
                return NotFound(new { message = "Menu item not found." });
            }

            var category = await _context.Categories.FindAsync(dto.CategoryId);
            if (category == null)
            {
                return BadRequest(new { message = "Invalid category ID." });
            }

            // Update details
            item.Name = dto.Name;
            item.Description = dto.Description;
            item.Price = dto.Price;
            item.IsAvailable = dto.IsAvailable;
            item.CategoryId = dto.CategoryId;

            // Handle image upload if a new image was provided
            if (image != null && image.Length > 0)
            {
                // Delete old image if it exists
                if (!string.IsNullOrEmpty(item.ImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, item.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "menu-items");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(image.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }

                item.ImageUrl = $"/images/menu-items/{uniqueFileName}";
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Menu item updated successfully." });
        }

        // DELETE: api/admin/menuitems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null)
            {
                return NotFound(new { message = "Menu item not found." });
            }

            // Delete image file from disk if it exists
            if (!string.IsNullOrEmpty(item.ImageUrl))
            {
                var imagePath = Path.Combine(_env.WebRootPath, item.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.MenuItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Menu item deleted successfully." });
        }
    }
}
