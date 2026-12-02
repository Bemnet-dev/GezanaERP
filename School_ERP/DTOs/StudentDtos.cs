namespace SchoolERP.DTOs;

public record StudentResponse(
    Guid Id,
    string AdmissionNo,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? Gender,
    string? Address,
    bool IsActive);

public record CreateStudentRequest(
    string AdmissionNo,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? Gender,
    string? Address);

public record UpdateStudentRequest(
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string? Gender,
    string? Address);