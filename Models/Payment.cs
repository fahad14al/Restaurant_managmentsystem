namespace ResturantApp.Models
{
    public class Payment
    {
        public int Id { get; set; }

        // Foreign Key to Order
        public int OrderId { get; set; }

        // One Payment belongs to One Order
        public Order? Order { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = "Cash on Delivery";

        public DateTime PaymentDate { get; set; } = DateTime.Now;
    }
}
