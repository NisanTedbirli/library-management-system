using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Repositories;

public class BookCopyRepository : BaseRepository<BookCopy>, IBookCopyRepository
{
    public BookCopyRepository(LibraryDbContext db) : base(db) { }

    public async Task<BookCopy?> GetAvailableCopyAsync(int bookId) =>
        await _db.BookCopies.FirstOrDefaultAsync(c => c.BookId == bookId && c.IsAvailable && !c.IsDeleted);

    public async Task<IEnumerable<BookCopy>> GetByBookAsync(int bookId) =>
        await _db.BookCopies.Where(c => c.BookId == bookId && !c.IsDeleted).ToListAsync();
}
