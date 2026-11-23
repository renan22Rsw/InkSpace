using InkSpace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InkSpace.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.Property(u => u.Id).HasDefaultValueSql("gen_random_uuid()").HasColumnName("id");

            entity.Property(u => u.Name).HasMaxLength(100).IsRequired().HasColumnName("name");
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired().HasColumnName("email");
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.HashPassword).IsRequired().HasColumnName("hash_password");
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");

            entity.Property(u => u.UpdatedAt).HasColumnName("updated_at");

        });

    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {


        UpdateTimestamps();

        return base.SaveChangesAsync(cancellationToken);
    }


    // This method updates UpdatedAt timestamps for User entities before saving changes to the database.


    private void UpdateTimestamps()
    {

        var entries = ChangeTracker.Entries<User>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }

        }

    }



    public DbSet<User> Users => Set<User>();
}

