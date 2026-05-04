using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Application.Services;

public class RentalService : IRentalService
{
    private const int MaxConcurrentRentals = 3;
    private const decimal LateFeeBlockThreshold = 50m;

    private readonly IRentalRepository _rentals;
    private readonly IBookRepository _books;
    private readonly IBookCopyRepository _copies;
    private readonly IMemberRepository _members;

    public RentalService(IRentalRepository rentals, IBookRepository books,
        IBookCopyRepository copies, IMemberRepository members)
    {
        _rentals = rentals;
        _books = books;
        _copies = copies;
        _members = members;
    }

    public async Task<(bool Success, string ErrorMessage)> RentBookAsync(int memberId, int bookId)
    {
        var activeCount = await _rentals.GetActiveRentalCountForMemberAsync(memberId);
        if (activeCount >= MaxConcurrentRentals)
            return (false, $"En fazla {MaxConcurrentRentals} kitap aynı anda kiralanabilir.");

        var outstandingFee = await _rentals.GetOutstandingLateFeeForMemberAsync(memberId);
        if (outstandingFee > LateFeeBlockThreshold)
            return (false, $"Ödenmemiş {outstandingFee:F2} TRY gecikme ücretiniz var. Yeni kiralama yapılamaz.");

        var copy = await _copies.GetAvailableCopyAsync(bookId);
        if (copy == null)
            return (false, "Bu kitabın müsait kopyası bulunmuyor.");

        var book = await _books.GetByIdAsync(bookId);
        if (book == null)
            return (false, "Kitap bulunamadı.");

        var dueDays = RentalDurationCalculator.CalculateDueDays(book.PageCount);
        var rental = new Rental
        {
            MemberId = memberId,
            CopyId = copy.Id,
            RentalDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.Date.AddDays(dueDays),
            Status = RentalStatus.Active
        };

        copy.IsAvailable = false;
        await _copies.UpdateAsync(copy);
        await _rentals.AddAsync(rental);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string ErrorMessage)> RequestReturnAsync(int rentalId)
    {
        var rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null) return (false, "Kiralama bulunamadı.");
        if (rental.Status != RentalStatus.Active && rental.Status != RentalStatus.Overdue)
            return (false, "Bu kiralama iade talebine uygun değil.");

        rental.Status = RentalStatus.ReturnRequested;
        await _rentals.UpdateAsync(rental);
        return (true, string.Empty);
    }

    public async Task<(bool Success, decimal LateFee)> ReturnBookAsync(int rentalId, int adminId)
    {
        var rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null ||
            (rental.Status != RentalStatus.Active &&
             rental.Status != RentalStatus.ReturnRequested &&
             rental.Status != RentalStatus.Overdue))
            return (false, 0);

        var returnDate = DateTime.UtcNow;
        decimal lateFee = 0;
        if (returnDate.Date > rental.DueDate.Date)
            lateFee = (returnDate.Date - rental.DueDate.Date).Days * rental.LateFeePerDay;

        rental.ReturnDate = returnDate;
        rental.Status = RentalStatus.Returned;
        rental.TotalLateFee = lateFee > 0 ? lateFee : null;
        rental.ProcessedByAdminId = adminId > 0 ? adminId : null;
        await _rentals.UpdateAsync(rental);

        var copy = await _copies.GetByIdAsync(rental.CopyId);
        if (copy != null)
        {
            copy.IsAvailable = true;
            await _copies.UpdateAsync(copy);
        }

        return (true, lateFee);
    }

    public async Task<IEnumerable<RentalDto>> GetMemberRentalsAsync(int memberId)
    {
        var rentals = await _rentals.GetByMemberAsync(memberId);
        return rentals.Select(Map);
    }

    public async Task<IEnumerable<RentalDto>> GetAllActiveRentalsAsync()
    {
        var rentals = await _rentals.GetActiveRentalsAsync();
        return rentals.Select(Map);
    }

    public async Task<IEnumerable<RentalDto>> GetOverdueRentalsAsync()
    {
        var rentals = await _rentals.GetOverdueRentalsAsync();
        return rentals.Select(Map);
    }

    public async Task<IEnumerable<RentalDto>> GetReturnRequestsAsync()
    {
        var rentals = await _rentals.GetReturnRequestsAsync();
        return rentals.Select(Map);
    }

    public async Task<decimal> CalculateCurrentLateFeeAsync(int rentalId)
    {
        var rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null) return 0;
        if (rental.Status != RentalStatus.Active && rental.Status != RentalStatus.Overdue) return 0;
        if (DateTime.UtcNow.Date <= rental.DueDate.Date) return 0;
        return (DateTime.UtcNow.Date - rental.DueDate.Date).Days * rental.LateFeePerDay;
    }

    public async Task MarkOverdueRentalsAsync() => await _rentals.MarkOverdueAsync();

    private static RentalDto Map(Rental r) => new()
    {
        Id = r.Id,
        MemberId = r.MemberId,
        MemberFullName = r.Member?.FullName ?? string.Empty,
        BookTitle = r.Copy?.Book?.Title ?? string.Empty,
        AuthorFullName = r.Copy?.Book?.Author?.FullName ?? string.Empty,
        RentalDate = r.RentalDate,
        DueDate = r.DueDate,
        ReturnDate = r.ReturnDate,
        Status = r.Status,
        LateFeePerDay = r.LateFeePerDay,
        TotalLateFee = r.TotalLateFee
    };
}
