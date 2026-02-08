using Microsoft.AspNetCore.Identity;

namespace PersonalFinanceTracker.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
