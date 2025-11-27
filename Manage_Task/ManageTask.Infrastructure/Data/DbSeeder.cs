using BCrypt.Net;
using ManageTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ManageTask.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void SeedData(TaskManagementDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if admin already exists
            if (!context.Users.Any(u => u.Email == "admin@taskmanager.com"))
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Email = "admin@taskmanager.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRole.ADMIN,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                context.SaveChanges();

                Console.WriteLine("✓ Admin user created successfully!");
                Console.WriteLine("  Email: admin@taskmanager.com");
                Console.WriteLine("  Password: Admin@123");
            }
        }
    }
}
