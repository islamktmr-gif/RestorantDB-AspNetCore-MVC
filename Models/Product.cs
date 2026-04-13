using System.ComponentModel.DataAnnotations;
namespace RestorantDB.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(100)]
        public string? Name { get; set; } 
        [Required(ErrorMessage = "Fiyat zorunludur.")]
        public decimal Price { get; set; } 
        [StringLength(500)]
        public string? Description { get; set; } 
        public string? ImageUrl { get; set; } 
    }
}


