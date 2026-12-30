using System.ComponentModel.DataAnnotations.Schema;

namespace wkdaventures_mirror.Models;

public class AttractionParkSummary
{
    [Column("attraction_id")]
    public int AttractionID { get; set; }

    [Column("attraction_name")]
    public string AttractionName { get; set; } = string.Empty;

    [Column("attraction_description")]
    public string? AttractionDescription { get; set; }

    [Column("price", TypeName = "decimal(10, 2)")]
    public decimal Price { get; set; }

    [Column("park_id")]
    public int ParkID { get; set; }

    [Column("park_name")]
    public string ParkName { get; set; } = string.Empty;

    [Column("location")]
    public string Location { get; set; } = string.Empty;

    [Column("park_description")]
    public string? ParkDescription { get; set; }
}
