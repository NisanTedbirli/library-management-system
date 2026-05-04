using LibraryManagementSystem.Application.DTOs;

namespace LibraryManagementSystem.Application.Interfaces.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<IEnumerable<BookDto>> SearchBooksAsync(string query);
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<IEnumerable<BookDto>> GetAvailableBooksAsync();
}
