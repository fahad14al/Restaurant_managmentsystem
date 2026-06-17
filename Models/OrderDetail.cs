namespace ResturantApp.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }

        // Foreign Key to Order
        public int OrderId { get; set; }

        // Many OrderDetails belong to One Order
        public Order? Order { get; set; }

        // Foreign Key to MenuItem
        public int MenuItemId { get; set; }

        // Many OrderDetails reference One MenuItem
        public MenuItem? MenuItem { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
}
