using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Repositories;

public class BookRepository : BaseRepository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext db) : base(db) { }

    public override async Task<IEnumerable<Book>> GetAllAsync() =>
        await _db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Include(b => b.ShelfLocation)
            .Include(b => b.Copies.Where(c => !c.IsDeleted))
            .ToListAsync();

    public override async Task<Book?> GetByIdAsync(int id) =>
        await _db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Include(b => b.ShelfLocation)
            .Include(b => b.Copies.Where(c => !c.IsDeleted))
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Book>> SearchAsync(string query)
    {
        var q = query.ToLower();
        return await _db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Include(b => b.ShelfLocation)
            .Include(b => b.Copies.Where(c => !c.IsDeleted))
            .Where(b => b.Title.ToLower().Contains(q) || b.ISBN.Contains(q)
                || b.Author.FirstName.ToLower().Contains(q) || b.Author.LastName.ToLower().Contains(q))
            .ToListAsync();
    }

    public async Task<Book?> GetByIsbnAsync(string isbn) =>
        await _db.Books.Include(b => b.Author).Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.ISBN == isbn);

    public async Task<IEnumerable<Book>> GetByCategoryAsync(int categoryId) =>
        await _db.Books.Include(b => b.Author).Include(b => b.Copies)
            .Where(b => b.CategoryId == categoryId).ToListAsync();

    public async Task<int> GetAvailableCopiesCountAsync(int bookId) =>
        await _db.BookCopies.CountAsync(c => c.BookId == bookId && c.IsAvailable && !c.IsDeleted);
}
