namespace wkdaventures_mirror.Models
{
    public class vw_CustomerBooking
    {
        public string ParkName { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string AttractionName { get; set; } = null!;
        public string AttractionDescription { get; set; } = null!;
        public int BookingID { get; set; }
        public int CustomerID { get; set; }
        public int AttractionID { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string email { get; set; } = null!;
        public string phone { get; set; } = null!;
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }

}
