using LibraryManagementSystem.Application.DTOs;

namespace LibraryManagementSystem.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResultDto> LoginMemberAsync(string email, string password);
    Task<AuthResultDto> LoginAdminAsync(string username, string password);
    Task<AuthResultDto> RegisterMemberAsync(string firstName, string lastName, string email, string password, string? phone);
    Task<(bool Success, string ErrorMessage)> ChangePasswordAsync(int memberId, string currentPassword, string newPassword);
}
