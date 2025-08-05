using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole 
                {
                    Id = "c7b801ec-ceef-440c-896a-7a1a8e578bce",
                    Name = "Employee",
                    NormalizedName = "EMPLOYEE"
                },
                new IdentityRole
                {
                    Id = "cfe3d217-a9c5-41e0-b199-7178d7e92b03",
                    Name = "Supervisor",
                    NormalizedName = "SUPERVISOR"
                },
                new IdentityRole 
                {                    
                    Id = "81486ff7-842c-4ecc-ae08-08afd3472c68",
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR" }
                );

            var hasher = new PasswordHasher<ApplicationUser>();

            builder.Entity<ApplicationUser>()
                .HasData(new ApplicationUser
                {
                    Id = "7f6466cc-e45f-49e3-94e5-56ddb49f240d",
                    Email = "admin@localhost.com",
                    NormalizedEmail = "ADMIN@LOCALHOST.COM",
                    NormalizedUserName = "ADMIN@LOCALHOST.COM",
                    UserName = "admin@localhost.com",
                    PasswordHash = hasher.HashPassword(null, "Admin123!@#"),
                    EmailConfirmed = true,
                    Firstname = "Default",
                    Lastname = "Admin",
                    DateOfBirth = new DateOnly(1950, 12, 01)
                });

            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = "81486ff7-842c-4ecc-ae08-08afd3472c68",
                    UserId = "7f6466cc-e45f-49e3-94e5-56ddb49f240d"
                });
        }

        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveAllocation> LeaveAllocations { get; set; }
        public DbSet<Period> Periods { get; set; }

    }
}
