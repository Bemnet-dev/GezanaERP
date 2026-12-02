using SchoolERP.DTOs;
using SchoolERP.Models;

namespace SchoolERP.Mappers;

public static class StudentMapper
{
    public static StudentResponse ToResponse(this Student s) =>
        new(s.Id, s.AdmissionNo, s.FirstName, s.LastName, s.DateOfBirth, s.Gender, s.Address, s.IsActive);

    public static Student ToEntity(this CreateStudentRequest r) => new()
    {
        AdmissionNo = r.AdmissionNo.Trim(),
        FirstName = r.FirstName.Trim(),
        LastName = r.LastName.Trim(),
        DateOfBirth = r.DateOfBirth,
        Gender = r.Gender,
        Address = r.Address
    };

    public static void ApplyTo(this UpdateStudentRequest r, Student s)
    {
        s.FirstName = r.FirstName.Trim();
        s.LastName = r.LastName.Trim();
        s.DateOfBirth = r.DateOfBirth;
        s.Gender = r.Gender;
        s.Address = r.Address;
    }
}