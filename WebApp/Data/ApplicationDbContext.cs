using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Car> Cars { get; set; }
	public DbSet<Client> Clients { get; set; }
	public DbSet<Order> Orders { get; set; }
	public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
    }
}

