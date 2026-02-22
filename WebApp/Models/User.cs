using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models
{
    [Table("users")]
    public class User {
        [Key] [Column("id")] public int Id { get; set; }
        [Column("login")] public string Login { get; set; } = "";
        [Column("password_hash")] public string PasswordHash { get; set; } = "";
        [Column("role_id")] public int RoleId { get; set; }
        [ForeignKey("RoleId")] public virtual Role? Role { get; set; }
    }
}

