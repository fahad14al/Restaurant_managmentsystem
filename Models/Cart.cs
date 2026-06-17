namespace ResturantApp.Models
{
    public class Cart
    {
        public int Id { get; set; }

        // Foreign Key to User
        public string UserId { get; set; }

        // One Cart belongs to One User
        public ApplicationUser? User { get; set; }

        // One Cart contains Many CartItems
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}

