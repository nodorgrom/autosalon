using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models
{
    [Table("cars")] // Явно указываем имя таблицы в Postgres
    public class Car
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("brand")]
        public string Brand { get; set; } = "";

        [Required]
        [Column("model")]
        public string Model { get; set; } = "";

        [Column("price")]
        public decimal Price { get; set; }

        [Column("year")]
        public int Year { get; set; }
    }
}

