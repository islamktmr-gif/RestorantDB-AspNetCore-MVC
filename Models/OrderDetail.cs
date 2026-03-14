using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace RestorantDB.Models
{
    public class OrderDetail
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; } // Hangi fişe ait?
        public int ProductId { get; set; } // Hangi yemek alındı?
        public string? ProductName { get; set; } // Yemeğin adı (Tabloda kolay göstermek için)
        public int Quantity { get; set; } // Kaç porsiyon?
        public decimal UnitPrice { get; set; } // O anki fiyatı neydi?
        [ForeignKey("OrderId")]
        public Order? Order { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
    }
}


