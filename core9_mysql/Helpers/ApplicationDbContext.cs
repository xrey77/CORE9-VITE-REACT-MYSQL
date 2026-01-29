using Microsoft.EntityFrameworkCore;
using core9_mysql.Entities;

namespace core9_mysql.Helpers;

public class ApplicationDbContext : DbContext
{        
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {}

    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Role> Roles {get; set;}
    public DbSet<Sale> Sales {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(u => u.Roles)
            .WithMany(r => r.Users)
            .UsingEntity(j => j.ToTable("UserRoles")); 
    }
}



