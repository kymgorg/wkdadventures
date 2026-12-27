using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace wkdaventures_mirror.Models
{
    [Table("Attraction")]
    public class Attraction
    {
        [Key]
        [Column("attraction_id")]
        public int AttractionID { get; set; }

        [Column("park_id")]
        public int ParkID { get; set; }

        [Required]
        [Column("attraction_name", TypeName = "nvarchar(150)")]
        [MaxLength(150)]
        public string AttractionName { get; set; } = null!;

        [Column("description", TypeName = "nvarchar(MAX)")]
        public string Description { get; set; } = null!;

        [Required]
        [Column("price", TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [ForeignKey(nameof(ParkID))]
        public virtual AdventurePark Park { get; set; } = null!;

    }
}
