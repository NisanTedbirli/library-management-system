namespace LibraryManagementSystem.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public string? Description { get; set; }
    public bool IsAvailableForRental { get; set; } = true;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int? ShelfLocationId { get; set; }
    public ShelfLocation? ShelfLocation { get; set; }

    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}
