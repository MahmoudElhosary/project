using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Models;

namespace P01_StudentSystem.Data
{
    public class StudentSystemContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=.;Database=StudentSystemDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Student
            modelBuilder.Entity<Student>(entity =>
            {
                entity.Property(s => s.Name)
                      .HasMaxLength(100)
                      .IsUnicode();

                entity.Property(s => s.PhoneNumber)
                      .HasColumnType("char(10)")
                      .IsUnicode(false)
                      .IsRequired(false);
            });

            // Course
            modelBuilder.Entity<Course>(entity =>
            {
                entity.Property(c => c.Name)
                      .HasMaxLength(80)
                      .IsUnicode();

                entity.Property(c => c.Description)
                      .IsUnicode()
                      .IsRequired(false);
            });

            // Resource
            modelBuilder.Entity<Resource>(entity =>
            {
                entity.Property(r => r.Name)
                      .HasMaxLength(50)
                      .IsUnicode();

                entity.Property(r => r.Url)
                      .IsUnicode(false);
            });

            // Homework
            modelBuilder.Entity<Homework>(entity =>
            {
                entity.Property(h => h.Content)
                      .IsUnicode(false);
            });

            // StudentCourse (Composite Key)
            modelBuilder.Entity<StudentCourse>()
                        .HasKey(sc => new { sc.StudentId, sc.CourseId });
        }
    }
}
