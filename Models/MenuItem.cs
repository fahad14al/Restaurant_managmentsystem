namespace ResturantApp.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; } = true;

        // Foreign Key to Category
        public int CategoryId { get; set; }

        // Many MenuItems belong to One Category
        public Category? Category { get; set; }

        // One MenuItem can have Many Reviews
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
