using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Domain.Entities;

public class Rental : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int CopyId { get; set; }
    public BookCopy Copy { get; set; } = null!;

    public DateTime RentalDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public RentalStatus Status { get; set; } = RentalStatus.Active;
    public decimal LateFeePerDay { get; set; } = 1.00m;
    public decimal? TotalLateFee { get; set; }

    public int? ProcessedByAdminId { get; set; }
    public Admin? ProcessedByAdmin { get; set; }
    public string? Notes { get; set; }

    public bool IsOverdue => ReturnDate == null && DateTime.UtcNow.Date > DueDate.Date;
    public int OverdueDays => IsOverdue ? (DateTime.UtcNow.Date - DueDate.Date).Days : 0;
}
