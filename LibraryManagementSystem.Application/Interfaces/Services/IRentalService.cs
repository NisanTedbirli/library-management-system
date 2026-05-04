using LibraryManagementSystem.Application.DTOs;

namespace LibraryManagementSystem.Application.Interfaces.Services;

public interface IRentalService
{
    Task<(bool Success, string ErrorMessage)> RentBookAsync(int memberId, int bookId);
    Task<(bool Success, string ErrorMessage)> RequestReturnAsync(int rentalId);
    Task<(bool Success, decimal LateFee)> ReturnBookAsync(int rentalId, int adminId);
    Task<IEnumerable<RentalDto>> GetMemberRentalsAsync(int memberId);
    Task<IEnumerable<RentalDto>> GetAllActiveRentalsAsync();
    Task<IEnumerable<RentalDto>> GetOverdueRentalsAsync();
    Task<IEnumerable<RentalDto>> GetReturnRequestsAsync();
    Task<decimal> CalculateCurrentLateFeeAsync(int rentalId);
    Task MarkOverdueRentalsAsync();
}
