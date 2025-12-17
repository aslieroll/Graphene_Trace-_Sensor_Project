using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sensor_Project.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        // Mesajı Gönderen Kişinin ID'si
        public int SenderId { get; set; }

        // Mesajı Alan Kişinin ID'si (Doktorsa hasta ID'si, hastaysa doktor ID'si)
        public int ReceiverId { get; set; }

        public string Content { get; set; } // Mesaj İçeriği
        public DateTime Timestamp { get; set; } = DateTime.Now; // Ne zaman atıldı?

        // Veritabanı ilişkileri (İsimleri çekmek için lazım)
        [ForeignKey("SenderId")]
        public virtual User Sender { get; set; }

        [ForeignKey("ReceiverId")]
        public virtual User Receiver { get; set; }
    }
}