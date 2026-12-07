using Microsoft.AspNetCore.Identity;

namespace HealthCare_Project.Entites
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
