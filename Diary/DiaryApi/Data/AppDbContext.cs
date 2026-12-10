using DiaryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<DiaryEntry> Entries => Set<DiaryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasIndex(user => user.Email).IsUnique();
        modelBuilder.Entity<DiaryEntry>().HasOne<AppUser>().WithMany()
            .HasForeignKey(entry => entry.OwnerId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<DiaryEntry>().Property(entry => entry.CreatedAt)
            .HasConversion(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
    }
}
