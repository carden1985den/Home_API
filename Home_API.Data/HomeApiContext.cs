using Home_API.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Home_API.Data
{
    public class HomeApiContext : DbContext
    {
        public DbSet<Device> Devices { get; set; }
        public DbSet<Room> Rooms { get; set; }

        public HomeApiContext(DbContextOptions<HomeApiContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Device>().ToTable("Devices");
            modelBuilder.Entity<Room>().ToTable("Rooms");
        }
    }
}
