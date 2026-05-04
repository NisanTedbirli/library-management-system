using BCrypt.Net;
using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Services;

public class AuthService : IAuthService
{
    private readonly IMemberRepository _members;
    private readonly IAdminRepository _admins;

    public AuthService(IMemberRepository members, IAdminRepository admins)
    {
        _members = members;
        _admins = admins;
    }

    public async Task<AuthResultDto> LoginMemberAsync(string email, string password)
    {
        var member = await _members.GetByEmailAsync(email);
        if (member == null || !member.IsActive)
            return Fail("E-posta veya şifre hatalı.");
        if (!BCrypt.Net.BCrypt.Verify(password, member.PasswordHash))
            return Fail("E-posta veya şifre hatalı.");
        return new AuthResultDto { Success = true, UserId = member.Id, FullName = member.FullName, Role = "Member" };
    }

    public async Task<AuthResultDto> LoginAdminAsync(string username, string password)
    {
        var admin = await _admins.GetByUsernameAsync(username);
        if (admin == null || !admin.IsActive)
            return Fail("Kullanıcı adı veya şifre hatalı.");
        if (!BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash))
            return Fail("Kullanıcı adı veya şifre hatalı.");
        return new AuthResultDto { Success = true, UserId = admin.Id, FullName = admin.FullName, Role = "Admin" };
    }

    public async Task<AuthResultDto> RegisterMemberAsync(string firstName, string lastName, string email, string password, string? phone)
    {
        var existing = await _members.GetByEmailAsync(email);
        if (existing != null)
            return Fail("Bu e-posta adresi zaten kayıtlı.");

        var member = new Member
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            PhoneNumber = phone,
            MembershipDate = DateTime.UtcNow
        };
        await _members.AddAsync(member);
        return new AuthResultDto { Success = true, UserId = member.Id, FullName = member.FullName, Role = "Member" };
    }

    public async Task<(bool Success, string ErrorMessage)> ChangePasswordAsync(int memberId, string currentPassword, string newPassword)
    {
        var member = await _members.GetByIdAsync(memberId);
        if (member == null)
            return (false, "Üye bulunamadı.");
        if (!BCrypt.Net.BCrypt.Verify(currentPassword, member.PasswordHash))
            return (false, "Mevcut şifre hatalı.");
        if (newPassword.Length < 6)
            return (false, "Yeni şifre en az 6 karakter olmalıdır.");

        member.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _members.UpdateAsync(member);
        return (true, string.Empty);
    }

    private static AuthResultDto Fail(string msg) => new() { Success = false, ErrorMessage = msg };
}
