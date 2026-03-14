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
    [Migration("20260314180952_AddProductsTable")]
    partial class AddProductsTable
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.3")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);
            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);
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


