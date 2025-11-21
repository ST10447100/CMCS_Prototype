using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CMCS_Prototype.Models;

namespace CMCS_Prototype.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
             : base(options)
        {
        }

        // Your entities
        public DbSet<Claim> Claims { get; set; }

        // If you add more models later (e.g. Lecturer, Module, etc.)
        // public DbSet<Lecturer> Lecturers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Optional: Custom configurations for Claim
            builder.Entity<Claim>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.HoursWorked).HasColumnType("decimal(18,2)");
                entity.Property(c => c.HourlyRate).HasColumnType("decimal(18,2)");
                entity.Property(c => c.TotalAmount).HasColumnType("decimal(18,2)");

                // If you want LecturerName to be required
                entity.Property(c => c.LecturerName).IsRequired().HasMaxLength(200);

                // Status default
                entity.Property(c => c.Status).HasDefaultValue("Pending Coordinator");

                // VerificationNotes can be long text
                entity.Property(c => c.VerificationNotes).HasMaxLength(1000);
            });

            // Seed roles (highly recommended so you don't have to create them manually every time)
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "1", Name = "Lecturer", NormalizedName = "LECTURER" },
                new IdentityRole { Id = "2", Name = "Coordinator", NormalizedName = "COORDINATOR" },
                new IdentityRole { Id = "3", Name = "Manager", NormalizedName = "MANAGER" },
                new IdentityRole { Id = "4", Name = "HR", NormalizedName = "HR" }
            );
        }
    }
}