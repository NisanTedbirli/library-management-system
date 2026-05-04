using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Application.DTOs;

public class RentalDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberFullName { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string AuthorFullName { get; set; } = string.Empty;
    public DateTime RentalDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public RentalStatus Status { get; set; }
    public decimal LateFeePerDay { get; set; }
    public decimal? TotalLateFee { get; set; }
    public int DaysRemaining => ReturnDate == null ? Math.Max(0, (DueDate.Date - DateTime.UtcNow.Date).Days) : 0;
    public int OverdueDays => (ReturnDate == null && DateTime.UtcNow.Date > DueDate.Date)
        ? (DateTime.UtcNow.Date - DueDate.Date).Days : 0;
    public bool IsOverdue => OverdueDays > 0;

    public string StatusLabel => Status switch
    {
        RentalStatus.Active          => "Aktif",
        RentalStatus.ReturnRequested => "İade Bekliyor",
        RentalStatus.Returned        => "İade Edildi",
        RentalStatus.Overdue         => "Gecikmiş",
        _                            => Status.ToString()
    };
}
