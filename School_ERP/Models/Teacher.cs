namespace SchoolERP.Models;

public class Teacher
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string EmployeeNo { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateOnly? HireDate { get; set; }
    public bool IsActive { get; set; } = true;
}