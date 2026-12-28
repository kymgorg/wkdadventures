using System.ComponentModel.DataAnnotations.Schema;

namespace wkdaventures_mirror.Models;

public class CustomerBookingSummary
{
    [Column("park_name")]
    public string ParkName { get; set; } = string.Empty;

    [Column("location")]
    public string Location { get; set; } = string.Empty;

    [Column("attraction_name")]
    public string AttractionName { get; set; } = string.Empty;

    [Column("price", TypeName = "decimal(10, 2)")]
    public decimal Price { get; set; }

    [Column("description")]
    public string? AttractionDescription { get; set; }

    [Column("booking_id")]
    public int BookingID { get; set; }

    [Column("customer_id")]
    public int CustomerID { get; set; }

    [Column("attraction_id")]
    public int AttractionID { get; set; }

    [Column("booking_date", TypeName = "date")]
    public DateTime BookingDate { get; set; }

    [Column("status")]
    public string Status { get; set; } = string.Empty;

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("total_price", TypeName = "decimal(10, 2)")]
    public decimal TotalPrice { get; set; }

    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("phone")]
    public string? Phone { get; set; }
}

