using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace RestorantDB.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public int TableNo { get; set; }
        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}


