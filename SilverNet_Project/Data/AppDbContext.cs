using Microsoft.EntityFrameworkCore;
using Template.Models;

namespace Template.Data
{
    // This class is the gateway to the Database 
    public class AppDbContext : DbContext
    {
        // Constructor of the class - it passes these options to the base class (DbContext) so it can setup the connection to the DB
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }  // Collection that represent the Users table in the DB
        public DbSet<Tenant> Tenants { get; set; }  // Collection that represent the Tenants table in the DB
    }
}
