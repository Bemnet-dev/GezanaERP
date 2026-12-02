namespace SchoolERP.Models;

public class Enrollment
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public DateOnly EnrolledOn { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
}