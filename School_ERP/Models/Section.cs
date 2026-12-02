namespace SchoolERP.Models;

public class Section
{
    public int Id { get; set; }
    public int GradeId { get; set; }
    public Grade Grade { get; set; } = null!;
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; } = 30;
}