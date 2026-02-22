using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models {
    [Table("clients")]
    public class Client {
        [Key] [Column("id")] public int Id { get; set; }
        [Column("fio")] public string Fio { get; set; } = "";
        [Column("phone")] public string? Phone { get; set; }
    }
}

