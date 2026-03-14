using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
namespace RestorantDB.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string? Email { get; set; } // Veritabanında UNIQUE olacak
        [Required]
        public string? Password { get; set; }
        [Required]
        public string? TcNo { get; set; } // Veritabanında UNIQUE olacak
        public string? DogumYeriIl { get; set; }
        public string? DogumYeriIlce { get; set; }
        public int RoleId { get; set; }
        public Role? Role { get; set; }
        public List<Reservation>? Reservations { get; set; }
    }
}


