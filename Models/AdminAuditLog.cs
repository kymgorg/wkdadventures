using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// MG Dec 26: The appsetting.json has a AutoCreate flag so you don't run a Add-Migration and Update-Database in this case

namespace wkdaventures_mirror.Models
{
    [Table("AdminAuditLog")]
    public class AdminAuditLog
    {
        [Key]
        [Column("audit_id")]
        public int AuditID { get; set; }

        [Required]
        [Column("admin_email")]
        [MaxLength(255)]
        public string AdminEmail { get; set; } = string.Empty;

        [Required]
        [Column("action")]
        [MaxLength(50)]
        public string Action { get; set; } = string.Empty; // e.g., Create, Edit, Delete

        [Required]
        [Column("entity_name")]
        [MaxLength(100)]
        public string EntityName { get; set; } = string.Empty; // e.g., AdventurePark, Attraction

        [Column("record_id")]
        [MaxLength(50)]
        public string? RecordID { get; set; }

        [Column("details")]
        public string? Details { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}