using Microsoft.EntityFrameworkCore;
using SchoolERP.Common;
using SchoolERP.Models;

namespace SchoolERP.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Guardian> Guardians => Set<Guardian>();
    public DbSet<StudentGuardian> StudentGuardians => Set<StudentGuardian>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<TeachingAssignment> TeachingAssignments => Set<TeachingAssignment>();
    public DbSet<Attendance> Attendance => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Table names (must match the tables you created in Neon)
        b.Entity<Role>().ToTable("roles");
        b.Entity<User>().ToTable("users");
        b.Entity<AcademicYear>().ToTable("academic_years");
        b.Entity<Grade>().ToTable("grades");
        b.Entity<Section>().ToTable("sections");
        b.Entity<Subject>().ToTable("subjects");
        b.Entity<Student>().ToTable("students");
        b.Entity<Guardian>().ToTable("guardians");
        b.Entity<StudentGuardian>().ToTable("student_guardians");
        b.Entity<Teacher>().ToTable("teachers");
        b.Entity<Enrollment>().ToTable("enrollments");
        b.Entity<TeachingAssignment>().ToTable("teaching_assignments");
        b.Entity<Attendance>().ToTable("attendance");

        // Composite key
        b.Entity<StudentGuardian>().HasKey(x => new { x.StudentId, x.GuardianId });

        // Column names: FirstName -> first_name, etc.
        foreach (var entity in b.Model.GetEntityTypes())
            foreach (var property in entity.GetProperties())
                property.SetColumnName(property.Name.ToSnakeCase());
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<IAuditable>()
                     .Where(e => e.State == EntityState.Modified))
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
        return base.SaveChangesAsync(ct);
    }
}