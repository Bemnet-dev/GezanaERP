using Microsoft.EntityFrameworkCore;
using SchoolERP.Common;
using SchoolERP.Data;
using SchoolERP.DTOs;
using SchoolERP.Mappers;

namespace SchoolERP.Services;

public class TeacherService : ITeacherService
{
    private readonly AppDbContext _db;
    public TeacherService(AppDbContext db) => _db = db;

    public async Task<PagedResult<TeacherResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Teachers.AsNoTracking().Where(t => t.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(t =>
                EF.Functions.ILike(t.FirstName, pattern) ||
                EF.Functions.ILike(t.LastName, pattern) ||
                EF.Functions.ILike(t.EmployeeNo, pattern));
        }

        var total = await query.CountAsync(ct);
        var teachers = await query
            .OrderBy(t => t.LastName).ThenBy(t => t.FirstName)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<TeacherResponse>(
            teachers.Select(t => t.ToResponse()).ToList(), page, pageSize, total);
    }

    public async Task<TeacherResponse> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var teacher = await _db.Teachers.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.IsActive, ct)
            ?? throw new NotFoundException($"Teacher {id} was not found.");
        return teacher.ToResponse();
    }

    public async Task<TeacherResponse> CreateAsync(CreateTeacherRequest request, CancellationToken ct)
    {
        var employeeNo = request.EmployeeNo.Trim();
        if (await _db.Teachers.AnyAsync(t => t.EmployeeNo == employeeNo, ct))
            throw new ConflictException($"Employee number '{employeeNo}' already exists.");

        var teacher = request.ToEntity();
        _db.Teachers.Add(teacher);
        await _db.SaveChangesAsync(ct);
        return teacher.ToResponse();
    }

    public async Task<TeacherResponse> UpdateAsync(Guid id, UpdateTeacherRequest request, CancellationToken ct)
    {
        var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == id && t.IsActive, ct)
            ?? throw new NotFoundException($"Teacher {id} was not found.");

        request.ApplyTo(teacher);
        await _db.SaveChangesAsync(ct);
        return teacher.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == id && t.IsActive, ct)
            ?? throw new NotFoundException($"Teacher {id} was not found.");

        teacher.IsActive = false; // soft delete
        await _db.SaveChangesAsync(ct);
    }
}