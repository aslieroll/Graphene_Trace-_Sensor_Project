using System;
using System.ComponentModel.DataAnnotations.Schema; // Required for ForeignKey 

namespace Sensor_Project.Models
{
    public class PressureFrame
    {
        public int Id { get; set; }

        // Foreign Key (for database relationship)
        public int UserId { get; set; }

        public DateTime Timestamp { get; set; }
        public double PeakPressureIndex { get; set; }
        public double ContactAreaPercent { get; set; }
        public string? RawDataJson { get; set; }
        public bool HasHighPressureWarning { get; set; }
        public string? WarningMessage { get; set; }

       
        [ForeignKey("UserId")]
        public User User { get; set; }

        // Clinician Comments
        public string? ClinicianComment { get; set; }
        public DateTime? CommentDate { get; set; }
    }
}