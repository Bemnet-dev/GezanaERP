using Microsoft.EntityFrameworkCore;
using SchoolERP.Common;
using SchoolERP.Data;
using SchoolERP.DTOs;
using SchoolERP.Mappers;

namespace SchoolERP.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _db;
    public StudentService(AppDbContext db) => _db = db;

    public async Task<PagedResult<StudentResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Students.AsNoTracking().Where(s => s.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(s =>
                EF.Functions.ILike(s.FirstName, pattern) ||
                EF.Functions.ILike(s.LastName, pattern) ||
                EF.Functions.ILike(s.AdmissionNo, pattern));
        }

        var total = await query.CountAsync(ct);
        var students = await query
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<StudentResponse>(
            students.Select(s => s.ToResponse()).ToList(), page, pageSize, total);
    }

    public async Task<StudentResponse> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var student = await _db.Students.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive, ct)
            ?? throw new NotFoundException($"Student {id} was not found.");
        return student.ToResponse();
    }

    public async Task<StudentResponse> CreateAsync(CreateStudentRequest request, CancellationToken ct)
    {
        var admissionNo = request.AdmissionNo.Trim();
        if (await _db.Students.AnyAsync(s => s.AdmissionNo == admissionNo, ct))
            throw new ConflictException($"Admission number '{admissionNo}' already exists.");

        var student = request.ToEntity();
        _db.Students.Add(student);
        await _db.SaveChangesAsync(ct);
        return student.ToResponse();
    }

    public async Task<StudentResponse> UpdateAsync(Guid id, UpdateStudentRequest request, CancellationToken ct)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id && s.IsActive, ct)
            ?? throw new NotFoundException($"Student {id} was not found.");

        request.ApplyTo(student);
        await _db.SaveChangesAsync(ct);
        return student.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id && s.IsActive, ct)
            ?? throw new NotFoundException($"Student {id} was not found.");

        student.IsActive = false; // soft delete: the row stays in Neon
        await _db.SaveChangesAsync(ct);
    }
}