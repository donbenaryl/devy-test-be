using be.Models;
using Microsoft.EntityFrameworkCore;

namespace be.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Engineer> Engineers { get; set; }
    public DbSet<Location> Locations { get; set; }
}
