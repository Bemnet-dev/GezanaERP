using SchoolERP.DTOs;
using SchoolERP.Models;

namespace SchoolERP.Mappers;

public static class TeacherMapper
{
    public static TeacherResponse ToResponse(this Teacher t) =>
        new(t.Id, t.EmployeeNo, t.FirstName, t.LastName, t.Phone, t.HireDate, t.IsActive);

    public static Teacher ToEntity(this CreateTeacherRequest r) => new()
    {
        EmployeeNo = r.EmployeeNo.Trim(),
        FirstName = r.FirstName.Trim(),
        LastName = r.LastName.Trim(),
        Phone = r.Phone,
        HireDate = r.HireDate
    };

    public static void ApplyTo(this UpdateTeacherRequest r, Teacher t)
    {
        t.FirstName = r.FirstName.Trim();
        t.LastName = r.LastName.Trim();
        t.Phone = r.Phone;
        t.HireDate = r.HireDate;
    }
}