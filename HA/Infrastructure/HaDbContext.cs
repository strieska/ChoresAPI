namespace HA.Infrastructure;

using HA.Domain;
using Microsoft.EntityFrameworkCore;

public class HaDbContext(DbContextOptions<HaDbContext> options) : DbContext(options)
{
    public DbSet<Chore> Chores => Set<Chore>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ChoreLog> ChoreLogs => Set<ChoreLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chore>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<ChoreLog>(e =>
        {
            e.HasOne(x => x.Chore)
                .WithMany()               // ← no navigation property
                .HasForeignKey(x => x.ChoreId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.User)
                .WithMany()               // ← no navigation property
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.Property(x => x.DoneAt)
                .IsRequired();
        });
    }
}
