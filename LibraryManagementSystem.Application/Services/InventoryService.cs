using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IBookRepository _books;
    private readonly IBookCopyRepository _copies;
    private readonly IShelfLocationRepository _shelves;
    private readonly ICategoryRepository _categories;
    private readonly IAuthorRepository _authors;
    private readonly IMemberRepository _members;

    public InventoryService(
        IBookRepository books,
        IBookCopyRepository copies,
        IShelfLocationRepository shelves,
        ICategoryRepository categories,
        IAuthorRepository authors,
        IMemberRepository members)
    {
        _books = books;
        _copies = copies;
        _shelves = shelves;
        _categories = categories;
        _authors = authors;
        _members = members;
    }

    public async Task<IEnumerable<BookDto>> GetInventoryAsync()
    {
        var books = await _books.GetAllAsync();
        return books.Select(b => new BookDto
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
            IsAvailableForRental = b.IsAvailableForRental
        });
    }

    public async Task AddBookAsync(Book book) => await _books.AddAsync(book);
    public async Task UpdateBookAsync(Book book) => await _books.UpdateAsync(book);

    public async Task AddCopyAsync(int bookId)
    {
        var copies = await _copies.GetByBookAsync(bookId);
        var nextNumber = copies.Any() ? copies.Max(c => c.CopyNumber) + 1 : 1;
        await _copies.AddAsync(new BookCopy { BookId = bookId, CopyNumber = nextNumber });
    }

    public async Task RemoveCopyAsync(int copyId) => await _copies.DeleteAsync(copyId);

    public async Task<IEnumerable<ShelfLocation>> GetShelvesAsync() =>
        await _shelves.GetAllAsync();

    public async Task<IEnumerable<Category>> GetCategoriesAsync() =>
        await _categories.GetAllAsync();

    public async Task<IEnumerable<Author>> GetAuthorsAsync() =>
        await _authors.GetAllAsync();

    public async Task<(bool Success, string ErrorMessage)> AddBookWithCopiesAsync(
        string title, string isbn, int pageCount, string? publisher, int? publishYear,
        int authorId, int categoryId, int? shelfLocationId, int copyCount)
    {
        if (string.IsNullOrWhiteSpace(title))
            return (false, "Kitap adı gereklidir.");
        if (string.IsNullOrWhiteSpace(isbn))
            return (false, "ISBN gereklidir.");
        if (pageCount <= 0)
            return (false, "Sayfa sayısı 0'dan büyük olmalıdır.");
        if (copyCount <= 0)
            return (false, "Kopya sayısı en az 1 olmalıdır.");

        var book = new Book
        {
            Title = title.Trim(),
            ISBN = isbn.Trim(),
            PageCount = pageCount,
            Publisher = publisher?.Trim(),
            PublishYear = publishYear,
            AuthorId = authorId,
            CategoryId = categoryId,
            ShelfLocationId = shelfLocationId
        };

        await _books.AddAsync(book);

        for (int i = 1; i <= copyCount; i++)
            await _copies.AddAsync(new BookCopy { BookId = book.Id, CopyNumber = i });

        return (true, string.Empty);
    }

    public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
    {
        var members = await _members.GetAllWithRentalsAsync();
        return members.Select(m => new MemberDto
        {
            Id = m.Id,
            FullName = m.FullName,
            Email = m.Email,
            PhoneNumber = m.PhoneNumber,
            MembershipDate = m.MembershipDate,
            IsActive = m.IsActive,
            ActiveRentalCount = m.Rentals.Count(r =>
                r.Status == RentalStatus.Active || r.Status == RentalStatus.ReturnRequested),
            TotalRentalCount = m.Rentals.Count
        });
    }

    public async Task<(bool Success, string ErrorMessage)> DeleteBookAsync(int bookId)
    {
        var book = await _books.GetByIdAsync(bookId);
        if (book == null)
            return (false, "Kitap bulunamadı.");
        await _books.DeleteAsync(bookId);
        return (true, string.Empty);
    }

    public async Task<(bool Success, bool IsNowAvailable)> ToggleRentalAvailabilityAsync(int bookId)
    {
        var book = await _books.GetByIdAsync(bookId);
        if (book == null)
            return (false, false);
        book.IsAvailableForRental = !book.IsAvailableForRental;
        await _books.UpdateAsync(book);
        return (true, book.IsAvailableForRental);
    }

    public async Task<(bool Success, string ErrorMessage)> UpdateBookDetailsAsync(
        int bookId, string title, string isbn, int pageCount,
        string? publisher, int? publishYear, int authorId, int categoryId, int? shelfLocationId)
    {
        var book = await _books.GetByIdAsync(bookId);
        if (book == null) return (false, "Kitap bulunamadı.");
        if (string.IsNullOrWhiteSpace(title)) return (false, "Kitap adı gereklidir.");
        if (pageCount <= 0) return (false, "Geçerli bir sayfa sayısı giriniz.");

        book.Title = title.Trim();
        book.ISBN = isbn.Trim();
        book.PageCount = pageCount;
        book.Publisher = publisher?.Trim();
        book.PublishYear = publishYear;
        book.AuthorId = authorId;
        book.CategoryId = categoryId;
        book.ShelfLocationId = shelfLocationId;
        await _books.UpdateAsync(book);
        return (true, string.Empty);
    }

    public async Task<Author> AddAuthorAsync(string firstName, string lastName)
    {
        var author = new Author { FirstName = firstName.Trim(), LastName = lastName.Trim() };
        await _authors.AddAsync(author);
        return author;
    }

    public async Task<(bool Success, bool IsNowActive)> ToggleMemberActiveAsync(int memberId)
    {
        await _members.ToggleActiveAsync(memberId);
        var member = await _members.GetByIdAsync(memberId);
        return (true, member?.IsActive ?? false);
    }
}
