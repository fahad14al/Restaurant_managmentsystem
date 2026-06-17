namespace ResturantApp.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        // Foreign Key to Cart
        public int CartId { get; set; }

        // Many CartItems belong to One Cart
        public Cart? Cart { get; set; }

        // Foreign Key to MenuItem
        public int MenuItemId { get; set; }

        // Many CartItems reference One MenuItem
        public MenuItem? MenuItem { get; set; }

        public int Quantity { get; set; }
    }
}
