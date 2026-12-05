
namespace OrderTracker.Models
{
    public class UnfinishedItemSearchResult
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public string OrderNumber { get; set; } = string.Empty;

        public string SchoolName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }

        public int OrderAge =>
            (DateTime.Today - OrderDate.Date).Days;

        public string Urgency
        {
            get
            {
                if (OrderAge <= 7)
                    return "Normal";

                if (OrderAge <= 14)
                    return "Perhatian";

                if (OrderAge <= 30)
                    return "Urgent";

                return "Sangat Urgent";
            }
        }
    }
}
