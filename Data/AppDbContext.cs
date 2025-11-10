using Microsoft.EntityFrameworkCore;
using AuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthenticationAPI.Data
{
    public class AppDbContext
        (DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.RoleType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.RoleDescription).IsRequired().HasMaxLength(255);
                entity.Property(e => e.CreatedAt).ValueGeneratedOnAdd();
                entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ModifiedBy).HasMaxLength(100);
                
                // Seed initial roles
                entity.HasData(
                    new Role 
                    { 
                        Id = 1, 
                        RoleName = "Basic User", 
                        RoleType = "User", 
                        RoleDescription = "Standard user with basic privileges",
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new Role 
                    { 
                        Id = 2, 
                        RoleName = "Administrator", 
                        RoleType = "Admin", 
                        RoleDescription = "System administrator with full privileges",
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                );
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Company).HasMaxLength(200);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).ValueGeneratedOnAdd();
                entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ModifiedBy).HasMaxLength(100);
                
                // Configure relationship with Role
                entity.HasOne(d => d.Role)
                      .WithMany(p => p.Users)
                      .HasForeignKey(d => d.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
