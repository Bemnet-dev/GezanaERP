namespace SchoolERP.Models;

public class Attendance
{
    public Guid Id { get; set; }
    public Guid EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
    public DateOnly Date { get; set; }
    public string Status { get; set; } = "present"; // present | absent | late | excused
    public string? Remarks { get; set; }
}