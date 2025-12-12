using Sensor_Project.Models; // for  User ve UserRole models
namespace Sensor_Project.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Create database if it does not exist
            context.Database.EnsureCreated();

            // If there are no users in the database, add the defaults
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        Username = "Admin",
                        Password = "123",
                        Role = UserRole.Admin,
                        FullName = "Sistem Manager"
                    },
                    new User
                    {
                        Username = "Doctor",
                        Password = "123",
                        Role = UserRole.Clinician,
                        FullName = "Dr. House"
                    },
                    new User
                    {
                        Username = "Patient",
                        Password = "123",
                        Role = UserRole.Patient,
                        FullName = "Donald Trump"
                    }
                );

                context.SaveChanges();
            }
        }
    }
}