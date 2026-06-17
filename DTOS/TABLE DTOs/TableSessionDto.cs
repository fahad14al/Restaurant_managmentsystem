namespace RestaurantOrderingSystem.DTOs.Table
{
    public class TableSessionDto
    {
        public string SessionId { get; set; }
        public int TableId { get; set; }
        public DateTime ExpiryTime { get; set; }
        public bool IsActive { get; set; }
    }
}