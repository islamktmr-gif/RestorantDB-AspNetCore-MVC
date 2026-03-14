using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RestorantDB.Models;
namespace RestorantDB.Migrations
{
    [DbContext(typeof(RestaurantDbContext))]
    [Migration("20260314185813_AddOrderTables")]
    partial class AddOrderTables
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.3")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);
            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);
            modelBuilder.Entity("RestorantDB.Models.Order", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                    b.Property<DateTime>("OrderDate")
                        .HasColumnType("datetime2");
                    b.Property<string>("Status")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");
                    b.Property<decimal>("TotalPrice")
                        .HasColumnType("decimal(18,2)");
                    b.Property<int>("UserId")
                        .HasColumnType("int");
                    b.HasKey("Id");
                    b.ToTable("Orders");
                });
            modelBuilder.Entity("RestorantDB.Models.OrderDetail", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                    b.Property<int>("OrderId")
                        .HasColumnType("int");
                    b.Property<int>("ProductId")
                        .HasColumnType("int");
                    b.Property<string>("ProductName")
                        .HasColumnType("nvarchar(max)");
                    b.Property<int>("Quantity")
                        .HasColumnType("int");
                    b.Property<decimal>("UnitPrice")
                        .HasColumnType("decimal(18,2)");
                    b.HasKey("Id");
                    b.HasIndex("OrderId");
                    b.HasIndex("ProductId");
                    b.ToTable("OrderDetails");
                });
            modelBuilder.Entity("RestorantDB.Models.Product", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");
                    b.Property<string>("ImageUrl")
                        .HasColumnType("nvarchar(max)");
                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");
                    b.Property<decimal>("Price")
                        .HasColumnType("decimal(18,2)");
                    b.HasKey("Id");
                    b.ToTable("Products");
                    b.HasData(
                        new
                        {
                            Id = 1,
                            Description = "�ncecik hamur, bol mozzarella ve taptaze �talyan sosuyla haz�rlanan efsane lezzet.",
                            ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                            Name = "Odun Ate�inde Pizza",
                            Price = 250.50m
                        },
                        new
                        {
                            Id = 2,
                            Description = "%100 dana eti, karamelize so�an ve �zel �ef sosumuzla damak �atlatan bir deneyim.",
                            ImageUrl = "https://images.unsplash.com/photo-1550547660-d9450f859349?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                            Name = "Gurme Kasap Burger",
                            Price = 220.00m
                        },
                        new
                        {
                            Id = 3,
                            Description = "G�nl�k haz�rlanan taze makarna ve fesle�enli pesto sosun muhte�em �talyan uyumu.",
                            ImageUrl = "https://images.unsplash.com/photo-1473093295043-cdd812d0e601?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                            Name = "Taze �talyan Makarnas�",
                            Price = 180.00m
                        });
                });
            modelBuilder.Entity("RestorantDB.Models.Reservation", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                    b.Property<string>("CustomerName")
                        .HasColumnType("nvarchar(max)");
                    b.Property<string>("Phone")
                        .HasColumnType("nvarchar(max)");
                    b.Property<DateTime>("ReservationDate")
                        .HasColumnType("datetime2");
                    b.Property<int>("TableNo")
                        .HasColumnType("int");
                    b.Property<int>("UserId")
                        .HasColumnType("int");
                    b.HasKey("Id");
                    b.HasIndex("UserId");
                    b.ToTable("Reservations");
                });
            modelBuilder.Entity("RestorantDB.Models.Role", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                    b.Property<string>("RoleName")
                        .HasColumnType("nvarchar(max)");
                    b.HasKey("Id");
                    b.ToTable("Roles");
                });
            modelBuilder.Entity("RestorantDB.Models.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                    b.Property<string>("DogumYeriIl")
                        .HasColumnType("nvarchar(max)");
                    b.Property<string>("DogumYeriIlce")
                        .HasColumnType("nvarchar(max)");
                    b.Property<string>("Email")
                        .IsRequired()
                        .HasColumnType("nvarchar(450)");
                    b.Property<string>("Password")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");
                    b.Property<int>("RoleId")
                        .HasColumnType("int");
                    b.Property<string>("TcNo")
                        .IsRequired()
                        .HasColumnType("nvarchar(450)");
                    b.HasKey("Id");
                    b.HasIndex("Email")
                        .IsUnique();
                    b.HasIndex("RoleId");
                    b.HasIndex("TcNo")
                        .IsUnique();
                    b.ToTable("Users");
                });
            modelBuilder.Entity("RestorantDB.Models.OrderDetail", b =>
                {
                    b.HasOne("RestorantDB.Models.Order", "Order")
                        .WithMany("OrderDetails")
                        .HasForeignKey("OrderId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                    b.HasOne("RestorantDB.Models.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                    b.Navigation("Order");
                    b.Navigation("Product");
                });
            modelBuilder.Entity("RestorantDB.Models.Reservation", b =>
                {
                    b.HasOne("RestorantDB.Models.User", "User")
                        .WithMany("Reservations")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                    b.Navigation("User");
                });
            modelBuilder.Entity("RestorantDB.Models.User", b =>
                {
                    b.HasOne("RestorantDB.Models.Role", "Role")
                        .WithMany("Users")
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                    b.Navigation("Role");
                });
            modelBuilder.Entity("RestorantDB.Models.Order", b =>
                {
                    b.Navigation("OrderDetails");
                });
            modelBuilder.Entity("RestorantDB.Models.Role", b =>
                {
                    b.Navigation("Users");
                });
            modelBuilder.Entity("RestorantDB.Models.User", b =>
                {
                    b.Navigation("Reservations");
                });
        }
    }
}


