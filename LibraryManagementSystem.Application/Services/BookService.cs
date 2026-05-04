using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _books;

    public BookService(IBookRepository books) => _books = books;

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _books.GetAllAsync();
        return books.Select(Map);
    }

    public async Task<IEnumerable<BookDto>> GetAvailableBooksAsync()
    {
        var books = await _books.GetAllAsync();
        return books
            .Where(b => b.IsAvailableForRental && b.Copies.Any(c => c.IsAvailable && !c.IsDeleted))
            .Select(Map);
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string query)
    {
        var books = await _books.SearchAsync(query);
        return books.Select(Map);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _books.GetByIdAsync(id);
        return book == null ? null : Map(book);
    }

    private static BookDto Map(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        AuthorFullName = b.Author?.FullName ?? string.Empty,
        CategoryName = b.Category?.Name ?? string.Empty,
        ISBN = b.ISBN,
        PageCount = b.PageCount,
        RentalDays = RentalDurationCalculator.CalculateDueDays(b.PageCount),
        TotalCopies = b.Copies.Count(c => !c.IsDeleted),
        AvailableCopies = b.Copies.Count(c => c.IsAvailable && !c.IsDeleted),
        ShelfPosition = b.ShelfLocation?.PositionLabel,
        Publisher = b.Publisher,
        PublishYear = b.PublishYear,
        Description = b.Description,
        IsAvailableForRental = b.IsAvailableForRental
    };
}
