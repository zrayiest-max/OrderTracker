
namespace OrderTracker.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string Description { get; set; } = string.Empty;

        public string LogType { get; set; } = "Automatic";

        public DateTime OccurredAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
