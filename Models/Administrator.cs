using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace wkdaventures_mirror.Models
{
    [Table("Administrator")]    
    public class Administrator
    {
        [Key]
        [Column("admin_id")]
        public int AdminID { get; set; }

        [Required]
        [Column("username", TypeName = "nvarchar(100)")]
        [MaxLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        [Column("email", TypeName = "nvarchar(255)")]
        [MaxLength(255)]
        public string Email { get; set; } = null!;

        [Required]
        [Column("password_hash", TypeName = "nvarchar(255)")]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = null!;


    }
}

