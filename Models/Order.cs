namespace OrderTracker.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; } = string.Empty;

        public string SchoolName { get; set; } = string.Empty;

        public string? TeacherName { get; set; }

        public string? Phone { get; set; }

        public string PIC { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
