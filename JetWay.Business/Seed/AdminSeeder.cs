using JetWay.Business.Helpers;
using JetWay.DataAccess;
using JetWay.Entities;
using JetWay.Entities.Enums;
using Microsoft.Extensions.Configuration;

namespace JetWay.Business.Seed
{
    public static class AdminSeeder
    {
        public static void Seed(AppDbContext context, IConfiguration configuration)
        {
            string email = configuration["AdminUser:Email"] ?? "admin@jetway.az";
            string password = configuration["AdminUser:Password"] ?? "Admin123!";

            bool exists = context.Users.Any(u => u.Email == email);

            if (exists)
            {
                return;
            }

            User admin = new User
            {
                FirstName = configuration["AdminUser:FirstName"] ?? "Admin",
                LastName = configuration["AdminUser:LastName"] ?? "JetWay",
                Email = email,
                Phone = configuration["AdminUser:Phone"] ?? string.Empty,
                PasswordHash = PasswordHelper.HashPassword(password),
                Role = UserRole.Admin
            };

            context.Users.Add(admin);
            context.SaveChanges();
        }
    }
}
