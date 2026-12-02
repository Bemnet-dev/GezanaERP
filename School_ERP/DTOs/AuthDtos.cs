namespace SchoolERP.DTOs;

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password, string Role);

public record AuthResponse(string Token, DateTime ExpiresAt, string Email, string Role);