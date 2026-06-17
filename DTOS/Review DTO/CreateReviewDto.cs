using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.DTOs.Review
{
    public class CreateReviewDto
    {
        [Required]
        public int MenuItemId { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}