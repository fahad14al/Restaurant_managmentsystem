namespace ResturantApp.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        // One Category → Many MenuItems
        public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}
