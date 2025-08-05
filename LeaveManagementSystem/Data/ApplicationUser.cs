
using Microsoft.AspNetCore.Identity;

namespace LeaveManagementSystem.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
