using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Domain.Entities;

public class BookCopy : BaseEntity
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int CopyNumber { get; set; }
    public BookCondition Condition { get; set; } = BookCondition.Good;
    public bool IsAvailable { get; set; } = true;
    public DateTime? AcquiredDate { get; set; }
    public string? Notes { get; set; }

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
