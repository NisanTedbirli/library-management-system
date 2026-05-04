using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Interfaces.Repositories;

public interface IBookRepository : IRepository<Book>
{
    Task<IEnumerable<Book>> SearchAsync(string query);
    Task<Book?> GetByIsbnAsync(string isbn);
    Task<IEnumerable<Book>> GetByCategoryAsync(int categoryId);
    Task<int> GetAvailableCopiesCountAsync(int bookId);
}
