using Sensor_Project.Models;

namespace Sensor_Project.Models
{
    public enum UserRole
    {
        Admin,
        Clinician,
        Patient
    }

    public class User 
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; } 
        public string FullName { get; set; }

        // Relationship: One User to Many PressureFrames
        public List<PressureFrame> PressureFrames { get; set; }
    }
}