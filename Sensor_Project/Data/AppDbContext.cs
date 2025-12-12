using Sensor_Project.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Sensor_Project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<PressureFrame> PressureFrames { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // If the user is deleted, their data should also be deleted (Cascade Delete)
            modelBuilder.Entity<PressureFrame>()
                .HasOne(p => p.User)
                .WithMany(u => u.PressureFrames)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}