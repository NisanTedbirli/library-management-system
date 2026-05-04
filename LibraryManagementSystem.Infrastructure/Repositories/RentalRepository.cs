using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;
using LibraryManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Repositories;

public class RentalRepository : BaseRepository<Rental>, IRentalRepository
{
    public RentalRepository(LibraryDbContext db) : base(db) { }

    private IQueryable<Rental> WithIncludes() =>
        _db.Rentals
            .Include(r => r.Member)
            .Include(r => r.Copy).ThenInclude(c => c.Book).ThenInclude(b => b.Author);

    public async Task<IEnumerable<Rental>> GetByMemberAsync(int memberId) =>
        await WithIncludes().Where(r => r.MemberId == memberId).ToListAsync();

    // Active + Overdue birlikte döner (admin paneli her ikisini görür)
    public async Task<IEnumerable<Rental>> GetActiveRentalsAsync() =>
        await WithIncludes()
            .Where(r => r.Status == RentalStatus.Active || r.Status == RentalStatus.Overdue)
            .ToListAsync();

    public async Task<IEnumerable<Rental>> GetOverdueRentalsAsync() =>
        await WithIncludes()
            .Where(r => r.Status == RentalStatus.Overdue)
            .ToListAsync();

    public async Task<IEnumerable<Rental>> GetReturnRequestsAsync() =>
        await WithIncludes()
            .Where(r => r.Status == RentalStatus.ReturnRequested)
            .ToListAsync();

    public async Task<int> GetActiveRentalCountForMemberAsync(int memberId) =>
        await _db.Rentals.CountAsync(r => r.MemberId == memberId &&
            (r.Status == RentalStatus.Active ||
             r.Status == RentalStatus.ReturnRequested ||
             r.Status == RentalStatus.Overdue));

    public async Task<decimal> GetOutstandingLateFeeForMemberAsync(int memberId)
    {
        var today = DateTime.UtcNow.Date;
        var rentals = await _db.Rentals
            .Where(r => r.MemberId == memberId &&
                (r.Status == RentalStatus.Overdue ||
                 (r.Status == RentalStatus.Active && r.DueDate.Date < today)))
            .ToListAsync();
        return rentals.Sum(r => (today - r.DueDate.Date).Days * r.LateFeePerDay);
    }

    public async Task<Rental?> GetActiveByCopyAsync(int copyId) =>
        await WithIncludes().FirstOrDefaultAsync(r =>
            r.CopyId == copyId &&
            (r.Status == RentalStatus.Active || r.Status == RentalStatus.Overdue));

    public async Task MarkOverdueAsync()
    {
        var today = DateTime.UtcNow.Date;
        await _db.Rentals
            .Where(r => r.Status == RentalStatus.Active && r.DueDate.Date < today)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Status, RentalStatus.Overdue));
    }
}
