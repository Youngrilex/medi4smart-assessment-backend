using Microsoft.EntityFrameworkCore;
using MediSmart.Api.Models;

namespace MediSmart.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Registration> Registrations => Set<Registration>();
    }
}
