using System.ComponentModel.DataAnnotations;
namespace RestorantDB.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; } // Siparişi veren müşterinin ID'si
        public DateTime OrderDate { get; set; } // Sipariş tarihi ve saati
        public decimal TotalPrice { get; set; } // Fişin genel toplamı
        [StringLength(50)]
        public string? Status { get; set; } // Siparişin Durumu: "Hazırlanıyor", "Yolda", "Teslim Edildi" vs.
        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}


