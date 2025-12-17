using Microsoft.EntityFrameworkCore;
using Sensor_Project.Models;

namespace Sensor_Project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Kullanıcılar Tablosu
        public DbSet<User> Users { get; set; }

        // Basınç Verileri Tablosu
        public DbSet<PressureFrame> PressureFrames { get; set; }

        // --- YENİ: Mesajlaşma Tablosu ---
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Kullanıcı silinirse basınç verileri de silinsin (Cascade Delete)
            modelBuilder.Entity<PressureFrame>()
                .HasOne(p => p.User)
                .WithMany(u => u.PressureFrames)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 2. Mesajlaşma İlişkileri (Çakışmayı önlemek için Restrict yapıyoruz)
            // Bir kullanıcı silinirse, gönderdiği mesajlar veritabanında kalsın (Hata vermemesi için)
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}