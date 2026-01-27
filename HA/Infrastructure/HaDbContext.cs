namespace HA.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Models;

public class HaDbContext(DbContextOptions<HaDbContext> options) : DbContext(options)
{
    public DbSet<Chore> Chores => Set<Chore>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ChoreLog> ChoreLogs => Set<ChoreLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Chore primary key
        modelBuilder.Entity<Chore>()
            .HasKey(c => c.Id);
        modelBuilder.Entity<Chore>()
            .Property(c => c.Id)
            .ValueGeneratedOnAdd();

        // User primary key
        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);
        modelBuilder.Entity<User>()
            .Property(u => u.Id)
            .ValueGeneratedOnAdd();

        // ChoreLog primary key
        modelBuilder.Entity<ChoreLog>()
            .HasKey(l => l.Id);
        modelBuilder.Entity<ChoreLog>()
            .Property(l => l.Id)
            .ValueGeneratedOnAdd();

        // Optional indexes for performance
        modelBuilder.Entity<ChoreLog>()
            .HasIndex(l => new { l.ChoreId, l.UserId });
        modelBuilder.Entity<ChoreLog>()
            .HasIndex(l => l.DoneAt);
    }
}
