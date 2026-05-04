using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Application.Interfaces.Repositories;

public interface IRentalRepository : IRepository<Rental>
{
    Task<IEnumerable<Rental>> GetByMemberAsync(int memberId);
    Task<IEnumerable<Rental>> GetActiveRentalsAsync();
    Task<IEnumerable<Rental>> GetOverdueRentalsAsync();
    Task<IEnumerable<Rental>> GetReturnRequestsAsync();
    Task<int> GetActiveRentalCountForMemberAsync(int memberId);
    Task<decimal> GetOutstandingLateFeeForMemberAsync(int memberId);
    Task<Rental?> GetActiveByCopyAsync(int copyId);
    Task MarkOverdueAsync();
}
