using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Interfaces.Repositories;

public interface IBookCopyRepository : IRepository<BookCopy>
{
    Task<BookCopy?> GetAvailableCopyAsync(int bookId);
    Task<IEnumerable<BookCopy>> GetByBookAsync(int bookId);
}
