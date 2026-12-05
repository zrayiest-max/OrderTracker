namespace OrderTracker.Models
{
    public class RecentOrder
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;

        public int OrderAge => (DateTime.Today - OrderDate.Date).Days;

        public string Urgency
        {
            get
            {
                if (Status == "Selesai" || Status == "Dibatalkan")
                    return "-";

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