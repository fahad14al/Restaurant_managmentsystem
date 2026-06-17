using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.DTOs.Category
{
    public class CreateCategoryDto
    {
        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }
    }
}