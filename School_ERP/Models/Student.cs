using SchoolERP.Common;

namespace SchoolERP.Models;

public class Student : IAuditable
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string AdmissionNo { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Enrollment> Enrollments { get; set; } = new();
    public List<StudentGuardian> StudentGuardians { get; set; } = new();
}