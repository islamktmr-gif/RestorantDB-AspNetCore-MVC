using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace RestorantDB.Models
{
    public class RestaurantDbContext:DbContext
    {
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options) { }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<User>()
                .HasIndex(u => u.TcNo)
                .IsUnique();
            modelBuilder.Entity<Product>().HasData(
                new Product 
                { 
                    Id = 1, 
                    Name = "Odun Ateşinde Pizza", 
                    Price = 250.50m, 
                    Description = "İncecik hamur, bol mozzarella ve taptaze İtalyan sosuyla hazırlanan efsane lezzet.", 
                    ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80" 
                },
                new Product 
                { 
                    Id = 2, 
                    Name = "Gurme Kasap Burger", 
                    Price = 220.00m, 
                    Description = "%100 dana eti, karamelize soğan ve özel şef sosumuzla damak çatlatan bir deneyim.", 
                    ImageUrl = "https://images.unsplash.com/photo-1550547660-d9450f859349?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80" 
                },
                new Product 
                { 
                    Id = 3, 
                    Name = "Taze İtalyan Makarnası", 
                    Price = 180.00m, 
                    Description = "Günlük hazırlanan taze makarna ve fesleğenli pesto sosun muhteşem İtalyan uyumu.", 
                    ImageUrl = "https://images.unsplash.com/photo-1473093295043-cdd812d0e601?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80" 
                }
            );
        }
    }
}


