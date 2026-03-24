using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserModel> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserModel>().Property(u => u.FirstName).HasMaxLength(100);
        modelBuilder.Entity<UserModel>().Property(u => u.LastName).HasMaxLength(100);
        modelBuilder.Entity<UserModel>().Property(u => u.Address).HasMaxLength(1000);
    }
}