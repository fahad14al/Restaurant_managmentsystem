using Microsoft.AspNetCore.Identity;

namespace ResturantApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        public string? Address { get; set; }

        // One User can have Many Orders
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        // One User can have One Cart
        public Cart? Cart { get; set; }

        // One User can write Many Reviews
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
