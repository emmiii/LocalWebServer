using Microsoft.EntityFrameworkCore;
using LocalWebServer.Models;

namespace LocalWebServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Skill> Skill => Set<Skill>();
    public DbSet<Department> Department => Set<Department>();
    public DbSet<Emergency> Emergency => Set<Emergency>();
    public DbSet<Resource> Resource => Set<Resource>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Staff>()
            .HasMany(s => s.Skills)
            .WithMany(); 
    }
}
    

