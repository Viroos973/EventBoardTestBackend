using EventBoardTestBackend.Data;
using EventBoardTestBackend.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EventBoardTestBackend.Inintialization
{
    public class DatabaseInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.Migrate();

            SeedRoles(context);
            SeedDefaultUsers(context);

            context.SaveChanges();
        }

        private static void SeedRoles(AppDbContext context)
        {
            if (!context.Roles.Any())
            {
                var roles = new List<Role>
                {
                    new Role { Id = Guid.NewGuid(), Name = "Student" },
                    new Role { Id = Guid.NewGuid(), Name = "Manager" },
                    new Role { Id = Guid.NewGuid(), Name = "Deanery" }
                };

                context.Roles.AddRange(roles);
            }
        }

        private static void SeedDefaultUsers(AppDbContext context)
        {
            if (!context.Users.Any())
            {
                var md5 = MD5.Create();
                var hash = md5.ComputeHash(Encoding.UTF8.GetBytes("admin123"));
                var passwordHash = Convert.ToBase64String(hash);

                var adminUser = new User
                {
                    Id = Guid.NewGuid(),
                    Name = "Admin",
                    Email = "admin@mail.ru",
                    Password = passwordHash,
                    IsAproved = true
                };

                context.Users.Add(adminUser);

                var deaneryRole = context.Roles.FirstOrDefault(r => r.Name == "Deanery");
                if (deaneryRole != null)
                {
                    var userRole = new UserRole
                    {
                        UserId = adminUser.Id,
                        RoleId = deaneryRole.Id
                    };
                    context.UserRoles.Add(userRole);
                }
            }
        }
    }
}
