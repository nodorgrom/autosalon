using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models {
    [Table("orders")]
    public class Order {
        [Key] [Column("id")] public int Id { get; set; }
        [Column("car_id")] public int CarId { get; set; }
        [Column("client_id")] public int ClientId { get; set; }
        [Column("total_sum")] public decimal TotalSum { get; set; }

        [ForeignKey("CarId")] public virtual Car? Car { get; set; }
        [ForeignKey("ClientId")] public virtual Client? Client { get; set; }
    }
}

