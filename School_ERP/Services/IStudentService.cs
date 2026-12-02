using SchoolERP.Common;
using SchoolERP.DTOs;

namespace SchoolERP.Services;

public interface IStudentService
{
    Task<PagedResult<StudentResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<StudentResponse> GetByIdAsync(Guid id, CancellationToken ct);
    Task<StudentResponse> CreateAsync(CreateStudentRequest request, CancellationToken ct);
    Task<StudentResponse> UpdateAsync(Guid id, UpdateStudentRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}