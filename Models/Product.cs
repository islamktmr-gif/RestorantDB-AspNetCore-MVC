using System.ComponentModel.DataAnnotations;
namespace RestorantDB.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(100)]
        public string? Name { get; set; } // Yemeğin Adı (Örn: Odun Ateşinde Pizza)
        [Required(ErrorMessage = "Fiyat zorunludur.")]
        public decimal Price { get; set; } // Yemeğin Fiyatı (Örn: 250.50)
        [StringLength(500)]
        public string? Description { get; set; } // Açıklaması (Örn: İncecik hamur, bol mozzarella...)
        public string? ImageUrl { get; set; } // Resim linki (İnternetten çekeceğimiz iştah açıcı görseller için)
    }
}


