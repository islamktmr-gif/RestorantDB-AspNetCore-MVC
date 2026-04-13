using System.ComponentModel.DataAnnotations;
namespace RestorantDB.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; } 
        public DateTime OrderDate { get; set; } 
        public decimal TotalPrice { get; set; } 
        [StringLength(50)]
        public string? Status { get; set; } 
        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}


