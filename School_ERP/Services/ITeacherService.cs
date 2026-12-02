using SchoolERP.Common;
using SchoolERP.DTOs;

namespace SchoolERP.Services;

public interface ITeacherService
{
    Task<PagedResult<TeacherResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<TeacherResponse> GetByIdAsync(Guid id, CancellationToken ct);
    Task<TeacherResponse> CreateAsync(CreateTeacherRequest request, CancellationToken ct);
    Task<TeacherResponse> UpdateAsync(Guid id, UpdateTeacherRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}