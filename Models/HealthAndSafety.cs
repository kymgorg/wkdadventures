using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wkdaventures_mirror.Models
{
    [Table("HealthAndSafety")]  
    public class HealthAndSafety
    {

        [Key]
        [Column("health_safety_id")]
        public int HealthAndSafetyID { get; set; }

        [Column("attraction_id")]
        public int AttractionID { get; set; }

        [Required]
        [Column("safety_guidelines", TypeName = "nvarchar(MAX)")]
        public string SafetyGuidelines { get; set; } = null!;

        [ForeignKey(nameof(AttractionID))]  
        public virtual Attraction Attraction { get; set; } = null!;

    }
}
