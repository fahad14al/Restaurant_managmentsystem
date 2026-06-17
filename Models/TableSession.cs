using System;
using RestaurantOrderingSystem.Models;

namespace ResturantApp.Models
{
    public class TableSession
    {
        public int Id { get; set; }

        public string SessionId { get; set; }   // GUID

        public int TableId { get; set; }
        public Table? Table { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime ExpiryTime { get; set; }

        public bool IsActive { get; set; }

        public bool IsCancelled { get; set; }

        public string? CancelledBy { get; set; } // Admin / Customer / Waiter
    }
}
