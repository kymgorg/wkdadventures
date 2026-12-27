using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace wkdaventures_mirror.Models
{
    [Table("Booking")]
    public class Booking
    {
        [Key]
        [Column("booking_id")]
        
        public int BookingID { get; set; }
        [Column("customer_id")]
        public int CustomerID { get; set; }
        
        [Column("attraction_id")]
        public int AttractionId { get; set; }

        [Column("park_id")] 
        public int ParkID { get; set; }
        

        [Required]
        [Column("status", TypeName = "nvarchar(20)")]
        [MaxLength(20)]
        public String Status { get; set; } = "Pending";

        [Column("booking_date", TypeName = "datetime")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd@HH:mm}")]
        public DateTime BookingDate { get; set; }

        [Column("created_at", TypeName = "datetime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("total_price", TypeName = "decimal(10, 2)")]    
        public decimal TotalPrice { get; set; }

        [ForeignKey(nameof(CustomerID))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(AttractionId))]
        public virtual Attraction Attraction { get; set; } = null!; 

    }
}
