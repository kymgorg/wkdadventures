using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace wkdaventures_mirror.Models
{
    [Table("Customer")]
    public class Customer
    {
        [Key]
        [Column("customer_id")]
        public int CustomerID { get; set; }

        [Required]
        [Column("first_name", TypeName = "nvarchar(100)")]
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Required]
        [Column("last_name", TypeName = "nvarchar(100)")]
        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Required]
        [Column("email", TypeName = "nvarchar(255)")]
        [MaxLength(255)]
        public string Email { get; set; } = null!;

        [Required]
        [Column("phone", TypeName = "nvarchar(30)")]
        [MaxLength(30)]
        public string Phone { get; set; } = null!;

        [Column("created_at", TypeName = "datetime")] 
        public DateTime CreatedAt { get; set; } = DateTime.Now;


    }
}

