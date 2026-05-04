namespace LibraryManagementSystem.Domain.Entities;

public class Admin : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Rental> ProcessedRentals { get; set; } = new List<Rental>();
}
