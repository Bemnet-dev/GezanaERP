namespace SchoolERP.DTOs;

public record TeacherResponse(
    Guid Id,
    string EmployeeNo,
    string FirstName,
    string LastName,
    string? Phone,
    DateOnly? HireDate,
    bool IsActive);

public record CreateTeacherRequest(
    string EmployeeNo,
    string FirstName,
    string LastName,
    string? Phone,
    DateOnly? HireDate);

public record UpdateTeacherRequest(
    string FirstName,
    string LastName,
    string? Phone,
    DateOnly? HireDate);