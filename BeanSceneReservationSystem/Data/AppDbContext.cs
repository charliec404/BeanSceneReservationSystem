using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using BeanSceneReservationSystem.Models;

namespace BeanSceneReservationSystem.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Sitting> Sittings { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ReservationTable> ReservationTables { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure optional one-to-one Customer and User relationship
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne(u => u.Customer)
                .HasForeignKey<Customer>(c => c.UserId)
                .IsRequired(false);

            // Seed Areas
            modelBuilder.Entity<Area>().HasData(
                new Area { AreaId = 1, AreaName = "Main" },
                new Area { AreaId = 2, AreaName = "Outside" },
                new Area { AreaId = 3, AreaName = "Balcony" }
            );

            // Seed Main Tables
            for (int i = 1; i <= 10; i++)
            {
                modelBuilder.Entity<Table>().HasData(
                    new Table
                    {
                        TableId = i,
                        TableNumber = $"M{i}",
                        AreaId = 1
                    }
                );
            }

            // Seed Outside Tables
            for (int i = 1; i <= 10; i++)
            {
                modelBuilder.Entity<Table>().HasData(
                    new Table
                    {
                        TableId = i + 10,
                        TableNumber = $"O{i}",
                        AreaId = 2
                    }
                );
            }

            // Seed Balcony Tables
            for (int i = 1; i <= 10; i++)
            {
                modelBuilder.Entity<Table>().HasData(
                    new Table
                    {
                        TableId = i + 20,
                        TableNumber = $"B{i}",
                        AreaId = 3
                    }
                );
            }
        }
    }
}