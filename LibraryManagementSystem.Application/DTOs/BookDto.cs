namespace LibraryManagementSystem.Application.DTOs;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AuthorFullName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public int RentalDays { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int RentedCopies => TotalCopies - AvailableCopies;
    public string? ShelfPosition { get; set; }
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public string? Description { get; set; }
    public bool IsAvailableForRental { get; set; } = true;
    public string RentalStatusLabel => IsAvailableForRental ? "Açık" : "Kapalı";
}
