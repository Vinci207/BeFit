using BeFit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TypCwiczenia> TypyCwiczen { get; set; }

        public DbSet<SesjaTreningowa> SesjeTreningowe { get; set; }

        public DbSet<WykonaneCwiczenie> WykonaneCwiczenia { get; set; }
    }
}