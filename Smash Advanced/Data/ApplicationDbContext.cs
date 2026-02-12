using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Smash_Advanced.Models;

namespace Smash_Advanced.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {

        public DbSet<Game> Games { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
