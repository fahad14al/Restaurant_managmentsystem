namespace RestaurantOrderingSystem.DTOs.Order
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int TableId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public List<OrderDetailDto> Items { get; set; }
    }

    public class OrderDetailDto
    {
        public string MenuItemName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}