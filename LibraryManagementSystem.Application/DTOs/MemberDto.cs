namespace LibraryManagementSystem.Application.DTOs;

public class MemberDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime MembershipDate { get; set; }
    public bool IsActive { get; set; }
    public int ActiveRentalCount { get; set; }
    public int TotalRentalCount { get; set; }
}
