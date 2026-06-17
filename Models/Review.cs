namespace ResturantApp.Models
{
    public class Review
    {
        public int Id { get; set; }

        // Foreign Key to MenuItem
        public int MenuItemId { get; set; }

        // Many Reviews belong to One MenuItem
        public MenuItem? MenuItem { get; set; }

        // Foreign Key to User
        public string UserId { get; set; }

        // One User can write Many Reviews
        public ApplicationUser? User { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}
