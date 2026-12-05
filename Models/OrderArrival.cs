
namespace OrderTracker.Models
{
    public class OrderArrival
    {
        public int Id { get; set; }

        public int OrderItemId { get; set; }

        public int QuantityReceived { get; set; }

        public DateTime ArrivalDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
