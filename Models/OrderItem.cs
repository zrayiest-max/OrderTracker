
namespace OrderTracker.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Quantity { get; set; }

        public int? UnitPrice { get; set; }

        public int ReceivedQuantity { get; set; }
        public int PendingReceivedQuantity { get; set; }

        public int RemainingQuantity => Quantity - ReceivedQuantity - PendingReceivedQuantity;

        public string Status { get; set; } = "Proses";

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
