using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.DTOs.Cart
{
    public class AddToCartDto
    {
        [Required]
        public int MenuItemId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}