using SchoolERP.DTOs;

namespace SchoolERP.Services;

public interface IAuthService
{
	Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct);
	Task RegisterAsync(RegisterRequest request, CancellationToken ct);
}