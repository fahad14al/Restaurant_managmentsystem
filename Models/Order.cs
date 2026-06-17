using System;
using System.Collections.Generic;

namespace ResturantApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        // Foreign Key to User
        public string UserId { get; set; }

        // One User can place Many Orders
        public ApplicationUser? User { get; set; }

        public int TableId { get; set; }

        public int TableSessionId { get; set; }

        public TableSession? TableSession { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } // Pending, Cooking, Served

        // One Order contains Many OrderDetails
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        // One Order has One Payment
        public Payment? Payment { get; set; }
    }
}
