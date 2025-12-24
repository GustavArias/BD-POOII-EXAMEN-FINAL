using Microsoft.AspNetCore.Identity;

namespace EF_POOII_GUSTAVO_ARIAS.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
