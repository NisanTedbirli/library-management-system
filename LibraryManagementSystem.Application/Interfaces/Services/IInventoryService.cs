using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Interfaces.Services;

public interface IInventoryService
{
    Task<IEnumerable<BookDto>> GetInventoryAsync();
    Task AddBookAsync(Book book);
    Task UpdateBookAsync(Book book);
    Task AddCopyAsync(int bookId);
    Task RemoveCopyAsync(int copyId);

    Task<IEnumerable<ShelfLocation>> GetShelvesAsync();
    Task<IEnumerable<Category>> GetCategoriesAsync();
    Task<IEnumerable<Author>> GetAuthorsAsync();
    Task<(bool Success, string ErrorMessage)> AddBookWithCopiesAsync(
        string title, string isbn, int pageCount, string? publisher, int? publishYear,
        int authorId, int categoryId, int? shelfLocationId, int copyCount);

    Task<IEnumerable<MemberDto>> GetAllMembersAsync();

    Task<(bool Success, string ErrorMessage)> DeleteBookAsync(int bookId);
    Task<(bool Success, bool IsNowAvailable)> ToggleRentalAvailabilityAsync(int bookId);
    Task<Author> AddAuthorAsync(string firstName, string lastName);
    Task<(bool Success, string ErrorMessage)> UpdateBookDetailsAsync(
        int bookId, string title, string isbn, int pageCount,
        string? publisher, int? publishYear, int authorId, int categoryId, int? shelfLocationId);
    Task<(bool Success, bool IsNowActive)> ToggleMemberActiveAsync(int memberId);
}
