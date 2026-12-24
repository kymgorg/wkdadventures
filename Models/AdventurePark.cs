using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace wkdaventures_mirror.Models
{
    [Table("AdventurePark")]
    public class AdventurePark
    {
        [Key]
        [Column("park_id")]
        public int ParkID { get; set; }

        [Required]
        [Column("park_name", TypeName = "nvarchar(150)")]
        [MaxLength(150)]
        public string ParkName { get; set; } = null!;

        [Required]
        [Column("location", TypeName = "nvarchar(255)")]
        [MaxLength(255)]
        public string Location { get; set; } = null!;

        [Column("description", TypeName = "nvarchar(MAX)")]
        public string Description { get; set; } = null!;
    }
}
