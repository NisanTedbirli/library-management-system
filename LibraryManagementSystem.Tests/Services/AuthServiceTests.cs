using FluentAssertions;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Domain.Entities;
using Moq;

namespace LibraryManagementSystem.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IMemberRepository> _members = new();
    private readonly Mock<IAdminRepository> _admins = new();

    private AuthService CreateService() => new(_members.Object, _admins.Object);

    private Member MakeActiveMember(string email = "test@test.com", string password = "pass123") => new()
    {
        Id = 1,
        FirstName = "Test",
        LastName = "User",
        Email = email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
        IsActive = true
    };

    [Fact]
    public async Task Login_WithCorrectCredentials_ReturnsSuccess()
    {
        var member = MakeActiveMember();
        _members.Setup(r => r.GetByEmailAsync("test@test.com")).ReturnsAsync(member);
        var svc = CreateService();

        var result = await svc.LoginMemberAsync("test@test.com", "pass123");

        result.Success.Should().BeTrue();
        result.UserId.Should().Be(1);
        result.FullName.Should().Be("Test User");
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsFail()
    {
        var member = MakeActiveMember();
        _members.Setup(r => r.GetByEmailAsync("test@test.com")).ReturnsAsync(member);
        var svc = CreateService();

        var result = await svc.LoginMemberAsync("test@test.com", "yanlisSifre");

        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithInactiveMember_ReturnsFail()
    {
        var member = MakeActiveMember();
        member.IsActive = false;
        _members.Setup(r => r.GetByEmailAsync("test@test.com")).ReturnsAsync(member);
        var svc = CreateService();

        var result = await svc.LoginMemberAsync("test@test.com", "pass123");

        result.Success.Should().BeFalse();
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsFail()
    {
        _members.Setup(r => r.GetByEmailAsync("existing@test.com"))
            .ReturnsAsync(MakeActiveMember("existing@test.com"));
        var svc = CreateService();

        var result = await svc.RegisterMemberAsync("Ad", "Soyad", "existing@test.com", "pass123", null);

        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().Contain("kayıtlı");
    }

    [Fact]
    public async Task ChangePassword_WithWrongCurrentPassword_ReturnsFail()
    {
        var member = MakeActiveMember();
        _members.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(member);
        var svc = CreateService();

        var (success, error) = await svc.ChangePasswordAsync(1, "yanlisMevcut", "yeniSifre123");

        success.Should().BeFalse();
        error.Should().Contain("hatalı");
    }
}
