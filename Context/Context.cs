using EF_5.Entities;
using Microsoft.EntityFrameworkCore;
namespace EF_5.Context;

internal class Context:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-5566K3T;Initial Catalog=Society;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        base.OnConfiguring(optionsBuilder);
    }
    DbSet<Person> People { get; set; }
    DbSet<Passport> Passports { get; set; }
    DbSet<Teacher> Teachers { get; set; }
    DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("People");

            entity.HasKey(p => p.PersonId);

            entity.Property(p => p.FullName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(p => p.Email)
                  .HasMaxLength(100);

            entity.Property(p => p.PhoneNumber)
                  .HasMaxLength(20);
            entity.HasOne(p => p.Passport)
                  .WithOne(p => p.Person)
                  .HasForeignKey<Passport>(p => p.PersonId);
        });
        modelBuilder.Entity<Passport>(entity =>
        {
            entity.ToTable("Passports");

            entity.HasKey(p => p.PassportId);

            entity.Property(p => p.PassportNumber)
                  .IsRequired()
                  .HasMaxLength(20);

            entity.Property(p => p.CountryOfIssue)
                  .HasMaxLength(50);
        });
        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("Teachers");

            entity.HasKey(t => t.TeacherId);

            entity.Property(t => t.FullName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(t => t.Subject)
                  .HasMaxLength(50);

            entity.Property(t => t.Email)
                  .HasMaxLength(100);
            entity.HasMany(t => t.Students)
                  .WithOne(s => s.Teacher)
                  .HasForeignKey(s => s.TeacherId);
        });
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");

            entity.HasKey(s => s.StudentId);

            entity.Property(s => s.FullName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(s => s.Email)
                  .HasMaxLength(100);
        });
    }

}
