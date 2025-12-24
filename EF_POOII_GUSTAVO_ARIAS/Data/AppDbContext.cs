using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EF_POOII_GUSTAVO_ARIAS.Models;

namespace EF_POOII_GUSTAVO_ARIAS.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        //public DbSet<Product> Product { get; set; }
    }
}
