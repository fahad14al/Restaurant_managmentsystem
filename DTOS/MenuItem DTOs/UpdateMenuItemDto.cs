using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.DTOs.MenuItem
{
    public class UpdateMenuItemDto
    {
        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; }

        public int CategoryId { get; set; }
    }
}