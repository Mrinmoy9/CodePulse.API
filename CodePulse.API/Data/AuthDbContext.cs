using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Define the roles with a hardcoded ConcurrencyStamp
            var readerRoleId = "abef1271-2921-48e8-b2f6-76435bd87885";
            var writterRoleId = "b45644c1-9b35-4a69-9551-bd60193d7627";

            // Create reader and writer roles
            var roles = new List<IdentityRole>
            {
                new IdentityRole()
                {
                    Id = readerRoleId,
                    Name = "Reader",
                    NormalizedName = "Reader".ToUpper(),
                    ConcurrencyStamp = readerRoleId // Using a static value
                },
                new IdentityRole()
                {
                    Id = writterRoleId,
                    Name = "Writter",
                    NormalizedName = "Writter".ToUpper(),
                    ConcurrencyStamp = writterRoleId // Using a static value
                }
            };

            // Seed the roles
            builder.Entity<IdentityRole>().HasData(roles);

            // Create an Admin User with hardcoded values for dynamic properties
            var adminUserId = "84e6c991-715b-47e8-8152-bd5a87bd5a60";
            var admin = new IdentityUser()
            {
                Id = adminUserId,
                UserName = "admin@codepulse.com",
                Email = "admin@codepulse.com",
                NormalizedEmail = "admin@codepulse.com".ToUpper(),
                NormalizedUserName = "admin@codepulse.com".ToUpper(),
                // Hardcoded values for properties that would otherwise be dynamic
                ConcurrencyStamp = "f0e817ca-6d0d-452a-adea-67e84eaee83a",
                SecurityStamp = "aeee1e8e-8826-472c-8e03-25f7806dd78c"
            };

            // Password hash must also be static
            //password: Coding@345
            admin.PasswordHash = "AQAAAAIAAYagAAAAEKD232U2wdPGYjj4aftm7BNUM7YU3cVEHuX1ECfJomLvqQGFdf27aj5MImOai2vV2w==";

            builder.Entity<IdentityUser>().HasData(admin);

            // Assign roles to Admin
            var adminRoles = new List<IdentityUserRole<string>>
            {
                new IdentityUserRole<string>()
                {
                    UserId = adminUserId,
                    RoleId = readerRoleId
                },
                new IdentityUserRole<string>()
                {
                    UserId = adminUserId,
                    RoleId = writterRoleId
                }
            };

            builder.Entity<IdentityUserRole<string>>().HasData(adminRoles);
        }
    }
}