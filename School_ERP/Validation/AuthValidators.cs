using FluentValidation;
using SchoolERP.DTOs;

namespace SchoolERP.Validation;

public class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class RegisterValidator : AbstractValidator<RegisterRequest>
{
    private static readonly string[] Roles = { "Admin", "Teacher", "Student", "Parent" };

    public RegisterValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.Role).Must(r => Roles.Contains(r))
            .WithMessage("Role must be Admin, Teacher, Student or Parent.");
    }
}